
int FUN_180594b80(undefined8 param_1,longlong *param_2,longlong param_3,uint *param_4,char param_5)

{
  uint uVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined4 uVar7;
  longlong lVar8;
  undefined8 uVar9;
  longlong lVar10;
  ulonglong uVar11;
  longlong *plVar12;
  undefined8 in_stack_ffffffffffffffb0;
  undefined4 uVar13;
  undefined8 in_stack_ffffffffffffffb8;
  undefined4 uVar14;
  longlong *plStack_30;
  longlong lStack_28;
  
  uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffffb0 >> 0x20);
  uVar14 = (undefined4)((ulonglong)in_stack_ffffffffffffffb8 >> 0x20);
  lVar8 = GetTickCount64();
  if (*(longlong *)(param_3 + 8) == 0) {
    for (puVar2 = *(undefined8 **)*param_2; puVar2 != (undefined8 *)*param_2;
        puVar2 = (undefined8 *)*puVar2) {
      if ((*(int *)(puVar2 + 2) != 2) && (*(int *)(puVar2 + 2) != 0x14)) goto code_r0x000180594bdf;
    }
  }
  else {
code_r0x000180594bdf:
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    uVar1 = *param_4;
    if ((lRam00000001808794c8 == 0) ||
       (iVar6 = WaitForSingleObject(lRam00000001808794c8,uVar1), iVar6 != 0)) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 == '\0') {
        return -0x1ffffff7;
      }
      uVar7 = GetLastError();
      uVar9 = FUN_18057a310();
      FUN_18057a4b0(uVar9,4,&UNK_1807ce220,&UNK_1807ce2b0,0x1b7,CONCAT44(uVar13,uVar1),
                    CONCAT44(uVar14,uVar7));
      return -0x1ffffff7;
    }
    if (iRam00000001808794dc != 0) {
      return iRam00000001808794dc;
    }
  }
  if (param_5 != '\0') {
    lStack_28 = 0;
    plStack_30 = (longlong *)FUN_180596c10();
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    EnterCriticalSection(0x180879520);
    FUN_1805a9af0(&plStack_30,*puRam0000000180879548,puRam0000000180879548);
    LeaveCriticalSection(0x180879520);
    plVar4 = plStack_30;
    if (lStack_28 != 0) {
      lVar8 = *plStack_30;
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        plVar12 = (longlong *)(lVar8 + 0x18);
        if (0xf < *(ulonglong *)(lVar8 + 0x30)) {
          plVar12 = (longlong *)*plVar12;
        }
        uVar9 = FUN_18057a310();
        FUN_18057a4b0(uVar9,4,&UNK_1807cbec0,&UNK_1807cbf08,0x136,
                      CONCAT44(uVar13,*(undefined4 *)(lVar8 + 0x10)),plVar12,
                      *(undefined4 *)(lVar8 + 0x14));
      }
      iVar6 = *(int *)(lVar8 + 0x14);
      plVar12 = (longlong *)*plVar4;
      *plVar4 = (longlong)plVar4;
      plVar4[1] = (longlong)plVar4;
      while (plVar12 != plVar4) {
        plVar3 = (longlong *)*plVar12;
        if (0xf < (ulonglong)plVar12[6]) {
          __3_YAXPEAX_Z(plVar12[3]);
        }
        plVar12[6] = 0xf;
        plVar12[5] = 0;
        *(undefined1 *)(plVar12 + 3) = 0;
        __3_YAXPEAX_Z(plVar12);
        plVar12 = plVar3;
      }
      __3_YAXPEAX_Z(plVar4);
      return iVar6;
    }
    plVar12 = (longlong *)*plStack_30;
    *plStack_30 = (longlong)plStack_30;
    plStack_30[1] = (longlong)plStack_30;
    lStack_28 = 0;
    while (plVar12 != plVar4) {
      plVar3 = (longlong *)*plVar12;
      if (0xf < (ulonglong)plVar12[6]) {
        __3_YAXPEAX_Z(plVar12[3]);
      }
      plVar12[6] = 0xf;
      plVar12[5] = 0;
      *(undefined1 *)(plVar12 + 3) = 0;
      __3_YAXPEAX_Z(plVar12);
      plVar12 = plVar3;
    }
    __3_YAXPEAX_Z(plVar4);
  }
  lVar10 = GetTickCount64();
  uVar11 = lVar10 - lVar8;
  if (*param_4 < uVar11) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar9 = FUN_18057a310();
      FUN_18057a4b0(uVar9,4,&UNK_1807cbf68,&UNK_1807cbf08,0x13f,uVar11);
    }
    return -0x1ffffff7;
  }
  *param_4 = *param_4 - (int)uVar11;
  return 0;
}

