"""Run against the isolated MealsCombinedDevelopment database, never production."""
import json, urllib.request, urllib.error, http.cookiejar, re, uuid, datetime
from concurrent.futures import ThreadPoolExecutor

API='http://localhost:5138'
WEB='http://localhost:5033'
checks=[]
def request(path, body=None, token=None, method=None):
    headers={'Content-Type':'application/json'}
    if token: headers['Authorization']='Bearer '+token
    data=None if body is None else json.dumps(body).encode()
    req=urllib.request.Request(API+path,data=data,headers=headers,method=method)
    try:
        with urllib.request.urlopen(req) as response: return response.status,json.loads(response.read() or b'null')
    except urllib.error.HTTPError as error:
        raw=error.read()
        try: result=json.loads(raw)
        except ValueError: result={}
        return error.code,result

def check(condition, label):
    assert condition,label
    checks.append(label)
    print('PASS:',label)

def login(email,password='123456'):
    status,result=request('/api/auth/login',{'email':email,'password':password})
    assert status==200,(status,result)
    return result['token']

admin=login('admin@company.com')
kitchen=login('kitchen@company.com')
employee=login('emp1@company.com')
suffix=uuid.uuid4().hex[:10]
password='Integration!'+suffix
status,customer=request('/api/auth/register',{'fullName':'Integration Customer','email':suffix+'@example.test','password':password,'confirmPassword':password,'phone':'09123456789'})
check(status==200,'Customer registration and shared authentication')
customer=customer['token']
check(request('/api/admin/account/users',token=customer)[0]==403,'Customer cannot list admin accounts')
check(request('/api/admin/menu/daily')[0]==401,'Draft menus require admin access')
status,foods=request('/api/admin/food',token=admin)
check(status==200 and len(foods['data'])>=2,'Admin food management reads shared foods')
food_ids=[f['foodId'] for f in foods['data'] if f['isActive']]
date=datetime.date.today()+datetime.timedelta(days=2)
menu_body={'menuDate':date.isoformat(),'mealType':'LUNCH','cutoffTime':datetime.datetime.combine(date,datetime.time(10)).isoformat(),
           'isPublished':False,'mainFoodIds':[food_ids[0]],'substituteFoodIds':[food_ids[1]]}
status,result=request('/api/admin/menu',menu_body,admin)
check(status==200,'Admin creates menu with source API contract')
menu_id=result['data']['menuId']
status,menus=request('/api/user/usermenus/upcoming',token=customer)
check(status==200 and all(m['menuId']!=menu_id for m in menus),'Customer cannot see unpublished menu')
status,result=request(f'/api/admin/menu/{menu_id}/publish',{'isPublished':True},admin,'PATCH')
check(status==200,'Admin publishes menu')
status,menus=request('/api/user/usermenus/upcoming',token=customer)
check(status==200 and any(m['menuId']==menu_id for m in menus),'Published menu reaches customer recommendations')
status,profile=request('/api/user/userprofile',token=customer)
check(status==200,'Customer profile and preferences load')
peanut=next(p['preferenceId'] for p in profile['preferences'] if p['code']=='PEANUT')
check(request('/api/user/userprofile/preferences',{'preferenceIds':[peanut]},customer,'PUT')[0]==200,'Dietary preferences save')
check(request('/api/user/userprofile/preferences',{'preferenceIds':[peanut]},customer,'PUT')[0]==200,'Dietary preference updates are repeatable')
def place(token,selection='MAIN',qty=2):
    return request('/api/user/userorders',{'menuId':menu_id,'foodId':food_ids[0], 'selectionType':selection,'quantity':qty,'overrideWarning':False},token)
status,result=place(customer)
check(status==200,'Customer places priced meal order')
order=result['data'];order_id=order['orderId']
check(order['paymentStatus']=='UNPAID' and order['quantity']==2,'Customer pricing and payment state')
check(request(f'/api/user/userorders/{order_id}/qr',token=employee)[0]==404,'Other users cannot read private QR ticket')
status,summary=request('/api/admin/kitchen/cooking-summary?date='+date.isoformat(),token=kitchen)
check(status==200 and summary['data']['totalMealQuantity']>=2,'Kitchen summary includes customer order')
status,scan=request('/api/admin/kitchen/qr/verify',{'qrToken':order['qrToken']},kitchen)
check(status==200 and scan['data']['requiresPayment'],'Unpaid pickup requests payment')
status,paid=request('/api/admin/kitchen/qr/confirm-payment',{'orderId':order_id,'paymentMethod':'CASH'},kitchen)
check(status==200 and paid['data']['orderStatus']=='PICKED_UP' and paid['data']['paymentStatus']=='PAID','Payment and pickup use canonical states')
check(request('/api/admin/kitchen/qr/verify',{'qrToken':order['qrToken']},kitchen)[0]==400,'Repeat QR scan is rejected')
check(request('/api/admin/kitchen/qr/confirm-payment',{'orderId':order_id,'paymentMethod':'CASH'},kitchen)[0]==400,'Repeat payment is rejected')
check(request('/api/user/feedback',{'orderId':order_id,'rating':5,'comment':'Integration test'},customer)[0]==200,'Customer feedback after pickup')
status,dashboard=request('/api/admin/dashboard',token=admin)
check(status==200 and dashboard['data']['summary']['averageRating']>0,'Admin analytics include feedback')
for extension in ('csv','excel'):
    req=urllib.request.Request(API+'/api/admin/kitchen/cooking-summary/export/'+extension+'?date='+date.isoformat(),headers={'Authorization':'Bearer '+kitchen})
    with urllib.request.urlopen(req) as response: check(response.status==200 and len(response.read())>0,'Kitchen export '+extension)
status,skip=place(employee,'SKIP',1)
if status!=200:  # Re-running the suite may encounter an existing employee order for this day.
    status,history=request('/api/user/userorders/my-orders',token=employee)
    old=next((o for o in history if o['menuId']==menu_id and o['orderStatus']!='CANCELLED'),None)
    if old: request(f"/api/user/userorders/{old['orderId']}",token=employee,method='DELETE')
    status,skip=place(employee,'SKIP',1)
check(status==200,'Employee can skip a meal')
check(request('/api/admin/kitchen/qr/verify',{'qrToken':skip['data']['qrToken']},kitchen)[0]==400,'Skipped meals cannot be collected')
check(place(customer,'SKIP')[0]==400,'Customer skip is rejected')
status,second=place(customer)
race_body={'orderId':second['data']['orderId'],'paymentMethod':'KPAY'}
with ThreadPoolExecutor(max_workers=2) as pool:
    outcomes=list(pool.map(lambda _:request('/api/admin/kitchen/qr/confirm-payment',race_body,kitchen)[0],range(2)))
check(outcomes.count(200)==1 and all(s in (200,400,409) for s in outcomes),'Concurrent pickup succeeds exactly once')
status,editable=place(customer)
edit_id=editable['data']['orderId']
status,edited=request(f'/api/user/userorders/{edit_id}',{'foodId':food_ids[1],'selectionType':'SUBSTITUTE','quantity':3},customer,'PUT')
check(status==200 and edited['data']['quantity']==3 and edited['data']['selectionType']=='SUBSTITUTE','Order editing preserves menu dish roles')
check(request(f'/api/user/userorders/{edit_id}',token=customer,method='DELETE')[0]==200,'Order cancellation')
check(request('/api/user/feedback',{'orderId':edit_id,'rating':0},customer)[0]==400,'Feedback validation rejects invalid rating')
closed=dict(menu_body,mealType='BREAKFAST',isPublished=True,cutoffTime=(datetime.datetime.now()-datetime.timedelta(days=1)).isoformat())
status,result=request('/api/admin/menu',closed,admin)
check(status==200,'Admin can save cutoff configuration')
check(request('/api/user/userorders',{'menuId':result['data']['menuId'],'foodId':food_ids[0],'selectionType':'MAIN','quantity':1},customer)[0]==400,'Ordering after cutoff is rejected')
status,staff=request('/api/admin/account/kitchen',{'fullName':'Integration Staff','email':'staff-'+suffix+'@example.test','password':password},admin)
check(status==200,'Admin creates a kitchen account')
staff_token=login('staff-'+suffix+'@example.test',password)
check(request(f"/api/admin/account/{staff['data']['userId']}/status",{'isActive':False},admin,'PATCH')[0]==200,'Admin deactivates an account')
check(request('/api/admin/kitchen/cooking-summary?date='+date.isoformat(),token=staff_token)[0]==401,'Deactivation invalidates an already issued token')
status,active_order=place(customer)
check(status==200,'Active order available for web edit form')

def web_login(email,pw):
    jar=http.cookiejar.CookieJar();opener=urllib.request.build_opener(urllib.request.HTTPCookieProcessor(jar))
    with opener.open(WEB+'/Auth/Login') as response: html=response.read().decode()
    csrf=re.search(r'name="__RequestVerificationToken"[^>]*value="([^"]+)"',html).group(1)
    from urllib.parse import urlencode
    payload=urlencode({'Email':email,'Password':pw,'__RequestVerificationToken':csrf}).encode()
    with opener.open(WEB+'/Auth/Login',payload) as response:
        assert response.status==200
        return opener,response.url,response.read().decode()

for email,pw,destination in [('admin@company.com','123456','AdminDashboard'),('kitchen@company.com','123456','KitchenPanel'),(suffix+'@example.test',password,'Menu')]:
    opener,url,html=web_login(email,pw)
    check(destination in url,'Website login routes '+destination+' role')
    if destination=='AdminDashboard':
        for path in ['/AdminAccount','/AdminFood','/AdminMenu','/KitchenPanel/Summary','/KitchenPanel/Checkin']:
            with opener.open(WEB+path) as response: check(response.status==200,'Admin page renders '+path)
    if destination=='Menu':
        for path in ['/Profile/Account','/Profile/Preferences','/Order/MyOrders',f'/Order/QrTicket/{order_id}']:
            with opener.open(WEB+path) as response: check(response.status==200,'Customer page renders '+path)
        try: opener.open(WEB+'/AdminAccount');raise AssertionError('Customer reached admin page')
        except urllib.error.HTTPError as error: check(error.code==403,'Website enforces role access')
        try: opener.open(WEB+'/Order/Cancel',b'id=1');raise AssertionError('Missing CSRF accepted')
        except urllib.error.HTTPError as error: check(error.code==400,'Website rejects form posts without antiforgery token')
        with opener.open(WEB+f"/Order/Edit/{active_order['data']['orderId']}") as response:
            check('Save order' in response.read().decode(),'Order edit form renders available menu dishes')
new_password='Changed!'+suffix+'123'
check(request('/api/user/userprofile/change-password',{'currentPassword':password,'newPassword':new_password,'confirmNewPassword':new_password},customer,'PUT')[0]==200,'Customer changes password through shared hasher')
check(request('/api/auth/login',{'email':suffix+'@example.test','password':password})[0]==401,'Previous password stops working')
check(bool(login(suffix+'@example.test',new_password)),'New password signs in')
print(f'Completed {len(checks)} integration checks.')
