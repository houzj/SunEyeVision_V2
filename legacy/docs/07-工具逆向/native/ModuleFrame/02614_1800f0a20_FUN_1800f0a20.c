
longlong FUN_1800f0a20(undefined8 *param_1,undefined8 param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined1 local_res8 [8];
  undefined8 *local_18;
  undefined8 *local_10;
  
  FUN_18006e9f0(param_1,&local_18,param_2);
  lVar2 = 0;
  for (puVar1 = local_18; puVar1 != local_10; puVar1 = (undefined8 *)*puVar1) {
    lVar2 = lVar2 + 1;
  }
  if ((local_18 == *(undefined8 **)*param_1) && (local_10 == (undefined8 *)*param_1)) {
    FUN_1800f0ad0(param_1);
  }
  else {
    while (local_18 != local_10) {
      puVar1 = (undefined8 *)*local_18;
      FUN_1800f1360(param_1,local_res8,local_18);
      local_18 = puVar1;
    }
  }
  return lVar2;
}

