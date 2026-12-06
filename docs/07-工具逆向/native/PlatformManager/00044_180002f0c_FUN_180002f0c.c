
ulonglong FUN_180002f0c(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4
                       ,undefined4 param_5,undefined4 *param_6)

{
  undefined4 uVar1;
  uint uVar2;
  ulonglong uVar3;
  undefined4 *puVar4;
  undefined4 auStack_28 [4];
  
  auStack_28[0] = 0;
  puVar4 = auStack_28;
  if (param_6 != (undefined4 *)0x0) {
    puVar4 = param_6;
  }
  uVar1 = func_0x000180148640();
  param_6._0_4_ = 0;
  uVar3 = FUN_180002dfc(1,uVar1,&param_6);
  if ((int)uVar3 == 0) {
    uVar2 = FUN_180002acc(param_1,param_2,param_3,param_4,param_5,puVar4);
    uVar3 = (ulonglong)uVar2;
    if (uVar2 == 0) {
      *(undefined8 *)((longlong)(int)param_6 * 0x10 + 0x18085d230) = *param_1;
      *(undefined4 *)((longlong)(int)param_6 * 0x10 + 0x18085d238) = *puVar4;
    }
    else {
      FUN_180002e58(1,uVar1);
    }
    uVar3 = uVar3 & 0xffffffff;
  }
  return uVar3;
}

