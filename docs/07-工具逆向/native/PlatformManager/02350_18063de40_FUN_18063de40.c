
void FUN_18063de40(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_30 [8];
  undefined8 uStack_28;
  longlong lStack_20;
  longlong lStack_18;
  
  lVar2 = *(longlong *)(param_2 + 0x18);
  lVar1 = SUB168(SEXT816(-0x29406b2a1a85bd43) * SEXT816(lVar2),8) + lVar2;
  lVar2 = lVar2 * 100 + ((lVar1 >> 0x17) - (lVar1 >> 0x3f)) * -1000000000;
  if (*(longlong *)(param_1 + 8) == 0) {
    FUN_180648ca0(lVar2,9,param_4,param_4,0xfffffffffffffffe);
  }
  else {
    FUN_18063d0a0(auStack_30,9);
    FUN_180648ca0(lVar2,9,param_4);
    if ((lStack_20 != 0) && (lStack_18 != 0)) {
      FUN_180647f00(uStack_28,lStack_18,lStack_18 + lStack_20);
    }
  }
  return;
}

