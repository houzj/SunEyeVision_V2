
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805940f0(longlong param_1,int param_2,int param_3,longlong param_4,longlong param_5)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  longlong lVar7;
  undefined8 ****ppppuVar8;
  undefined1 auStack_128 [32];
  longlong lStack_108;
  int iStack_100;
  int iStack_f8;
  undefined8 uStack_e8;
  undefined8 ***apppuStack_e0 [3];
  ulonglong uStack_c8;
  char acStack_b8 [128];
  ulonglong uStack_38;
  longlong lVar6;
  
  uStack_e8 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_128;
  if ((((param_2 < 1) || (param_3 < 1)) || (param_4 == 0)) || (param_5 == 0)) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      lStack_108 = CONCAT44(lStack_108._4_4_,0x39);
      iStack_100 = param_2;
      iStack_f8 = param_3;
      FUN_18057a4b0(uVar4,4,&UNK_1807cbce0,&UNK_1807cbcc0);
    }
  }
  else {
    *(int *)(param_1 + 0x80) = param_2;
    *(int *)(param_1 + 0x84) = param_3;
    FUN_180577de0(param_1 + 0x110,&UNK_1807c90ad,0);
    acStack_b8[0] = '\0';
    func_0x000180746610(acStack_b8 + 1,0,0x7f);
    iVar3 = GetCurrentProcessId();
    FUN_18058f9c0(apppuStack_e0);
    ppppuVar8 = apppuStack_e0;
    if (0xf < uStack_c8) {
      ppppuVar8 = (undefined8 ****)apppuStack_e0[0];
    }
    lStack_108 = param_4;
    iStack_100 = iVar3;
    _snprintf(acStack_b8,0x7f,&UNK_1807cbcd8,ppppuVar8);
    lVar5 = 0;
    lVar6 = lVar5;
    if (acStack_b8[0] != '\0') {
      lVar7 = -1;
      do {
        lVar1 = lVar7 + 1;
        lVar6 = lVar7 + 1;
        lVar7 = lVar7 + 1;
      } while (acStack_b8[lVar1] != '\0');
    }
    FUN_180577de0(param_1 + 0x98,acStack_b8,lVar6);
    ppppuVar8 = apppuStack_e0;
    if (0xf < uStack_c8) {
      ppppuVar8 = (undefined8 ****)apppuStack_e0[0];
    }
    lStack_108 = param_5;
    iStack_100 = iVar3;
    _snprintf(acStack_b8,0x7f,&UNK_1807cbcd8,ppppuVar8);
    if (acStack_b8[0] != '\0') {
      lVar6 = -1;
      do {
        lVar5 = lVar6 + 1;
        lVar7 = lVar6 + 1;
        lVar6 = lVar5;
      } while (acStack_b8[lVar7] != '\0');
    }
    FUN_180577de0(param_1 + 200,acStack_b8,lVar5);
    FUN_180602070(param_1 + 0x130);
    FUN_180602070(param_1 + 0x140);
    if (0xf < uStack_c8) {
      __3_YAXPEAX_Z(apppuStack_e0[0]);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_128);
  return;
}

