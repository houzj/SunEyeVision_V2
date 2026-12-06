
int FUN_180594ea0(longlong param_1,int param_2,undefined8 *param_3)

{
  longlong lVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong lVar4;
  char cVar5;
  uint uVar6;
  int iVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  longlong *plVar10;
  uint uVar11;
  undefined8 in_stack_ffffffffffffffa0;
  undefined4 uVar13;
  undefined8 uVar12;
  longlong *plStack_30;
  longlong lStack_28;
  
  uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffffa0 >> 0x20);
  uVar6 = param_2 * 10000;
  uVar11 = *(uint *)(param_1 + 0x80);
  if ((*(uint *)(param_1 + 0x80) <= uVar6) && (uVar11 = uVar6, *(uint *)(param_1 + 0x84) < uVar6)) {
    uVar11 = *(uint *)(param_1 + 0x84);
  }
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar9 = FUN_18057a310();
    uVar12 = CONCAT44(uVar13,uVar11);
    FUN_18057a4b0(uVar9,2,&UNK_1807cbe88,&UNK_1807cbea0,0x103,uVar12);
    uVar13 = (undefined4)((ulonglong)uVar12 >> 0x20);
  }
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  if ((lRam00000001808794c0 == 0) ||
     (iVar7 = WaitForSingleObject(lRam00000001808794c0,uVar11), iVar7 != 0)) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar8 = GetLastError();
      uVar9 = FUN_18057a310();
      uVar12 = CONCAT44(uVar13,uVar11);
      FUN_18057a4b0(uVar9,4,&UNK_1807ce100,&UNK_1807ce0d8,0x18e,uVar12,uVar8);
      uVar13 = (undefined4)((ulonglong)uVar12 >> 0x20);
    }
    iVar7 = -0x1ffffff7;
  }
  else {
    *param_3 = uRam0000000180879570;
    iVar7 = iRam00000001808794d8;
    if (iRam00000001808794d8 == 0) {
      lStack_28 = 0;
      plStack_30 = (longlong *)FUN_180596c10();
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      EnterCriticalSection(0x1808794e8);
      FUN_1805a9af0(&plStack_30,*puRam0000000180879510,puRam0000000180879510);
      LeaveCriticalSection(0x1808794e8);
      lVar4 = lStack_28;
      plVar3 = plStack_30;
      if (lStack_28 == 0) {
        iVar7 = 0;
      }
      else {
        lVar1 = *plStack_30;
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          plVar10 = (longlong *)(lVar1 + 0x18);
          if (0xf < *(ulonglong *)(lVar1 + 0x30)) {
            plVar10 = (longlong *)*plVar10;
          }
          uVar9 = FUN_18057a310();
          FUN_18057a4b0(uVar9,4,&UNK_1807cbfa0,&UNK_1807cbf38,0x175,lVar4,
                        *(undefined4 *)(lVar1 + 0x10),plVar10,*(undefined4 *)(lVar1 + 0x14));
        }
        iVar7 = *(int *)(lVar1 + 0x14);
      }
      plVar10 = (longlong *)*plVar3;
      *plVar3 = (longlong)plVar3;
      plVar3[1] = (longlong)plVar3;
      while (plVar10 != plVar3) {
        plVar2 = (longlong *)*plVar10;
        if (0xf < (ulonglong)plVar10[6]) {
          __3_YAXPEAX_Z(plVar10[3]);
        }
        plVar10[6] = 0xf;
        plVar10[5] = 0;
        *(undefined1 *)(plVar10 + 3) = 0;
        __3_YAXPEAX_Z(plVar10);
        plVar10 = plVar2;
      }
      __3_YAXPEAX_Z(plVar3);
      return iVar7;
    }
  }
  cVar5 = FUN_18057a5b0(4);
  if (cVar5 != '\0') {
    uVar9 = FUN_18057a310();
    FUN_18057a4b0(uVar9,4,&UNK_1807cbff0,&UNK_1807cbf38,0x16c,CONCAT44(uVar13,iVar7));
  }
  return iVar7;
}

