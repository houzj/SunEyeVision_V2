
longlong FUN_1800f0da0(undefined8 *param_1,undefined8 param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined8 local_res8;
  undefined1 local_res18 [16];
  undefined8 *local_28;
  undefined8 *local_20;
  
  FUN_18006e9f0(param_1,&local_28,param_2);
  lVar2 = 0;
  for (puVar1 = local_28; puVar1 != local_20; puVar1 = (undefined8 *)*puVar1) {
    lVar2 = lVar2 + 1;
  }
  if ((local_28 == *(undefined8 **)*param_1) && (local_20 == (undefined8 *)*param_1)) {
    FUN_180091850(param_1);
    local_res8 = *param_1;
    param_1[3] = param_1[2];
    FUN_1800705b0(param_1 + 2,local_res18,param_1[2],0x10,&local_res8);
    param_1[5] = 7;
    param_1[6] = 8;
    return lVar2;
  }
  while (local_28 != local_20) {
    puVar1 = (undefined8 *)*local_28;
    FUN_1800f1500(param_1,&local_res8,local_28);
    local_28 = puVar1;
  }
  return lVar2;
}

