
void FUN_18063df00(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined1 auStack_30 [8];
  undefined8 uStack_28;
  longlong lStack_20;
  longlong lStack_18;
  
  FUN_18063d0a0(auStack_30,10,param_1 + 8,param_4,0xfffffffffffffffe);
  lVar1 = *(longlong *)(param_2 + 0x18) +
          SUB168(SEXT816(-0x29406b2a1a85bd43) * SEXT816(*(longlong *)(param_2 + 0x18)),8);
  FUN_180646a60((lVar1 >> 0x17) - (lVar1 >> 0x3f),param_4);
  if ((lStack_20 != 0) && (lStack_18 != 0)) {
    FUN_180647f00(uStack_28,lStack_18,lStack_18 + lStack_20);
  }
  return;
}

