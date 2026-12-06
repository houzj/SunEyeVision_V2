
undefined8 *
FUN_180701950(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4)

{
  undefined8 *puVar1;
  longlong lVar2;
  
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  lVar2 = param_4[1] + param_2[1] + param_3[1];
  if (lVar2 == 0) {
    param_1[2] = 0;
    puVar1 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar1 = (undefined8 *)*param_1;
    }
    *(undefined1 *)puVar1 = 0;
  }
  else {
    FUN_180581f70(param_1,lVar2,0,param_4,1,0xfffffffffffffffe,param_1);
  }
  puVar1 = param_1;
  if (0xf < (ulonglong)param_1[3]) {
    puVar1 = (undefined8 *)*param_1;
  }
  func_0x000180746604(puVar1,*param_2,param_2[1]);
  lVar2 = param_2[1];
  func_0x000180746604((longlong)puVar1 + lVar2,*param_3,param_3[1]);
  func_0x000180746604(param_3[1] + (longlong)puVar1 + lVar2,*param_4,param_4[1]);
  return param_1;
}

