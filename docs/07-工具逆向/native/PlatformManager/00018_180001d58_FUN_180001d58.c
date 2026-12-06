
longlong FUN_180001d58(longlong param_1,int param_2)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  longlong lVar4;
  
  lVar1 = FUN_180001d20();
  lVar4 = 0;
  uVar3 = 0;
  if (lVar1 != 0) {
    for (; lVar4 < param_2; lVar4 = lVar4 + 1) {
      uVar2 = FUN_180001cb0(*(undefined8 *)(param_1 + lVar4 * 8));
      if (lVar4 == 0) {
        *(undefined8 *)(lVar1 + 0x10) = uVar2;
      }
      else {
        uVar2 = func_0x000180001bf8(uVar3,uVar2);
      }
      uVar3 = uVar2;
    }
  }
  return lVar1;
}

