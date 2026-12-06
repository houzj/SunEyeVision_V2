
undefined8 FUN_1806c1f90(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  
  if (param_1 == 0) {
    lVar1 = func_0x000180745d1e(0x30);
    if (lVar1 == 0) {
      uVar2 = 0;
    }
    else {
      uVar2 = FUN_180706b40(lVar1);
    }
  }
  else {
    lVar1 = FUN_1806f62a0(param_1,0x180859778,0x30,param_4,0xfffffffffffffffe);
    if (lVar1 == 0) {
      uVar2 = 0;
    }
    else {
      uVar2 = FUN_180706b40(lVar1);
    }
    FUN_1806f6240(param_1,uVar2,&UNK_1806c6cf0);
  }
  return uVar2;
}

