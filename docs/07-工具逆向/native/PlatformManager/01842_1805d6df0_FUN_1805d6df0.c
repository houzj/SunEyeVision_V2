
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805d6df0(undefined8 param_1,char *param_2,int param_3)

{
  longlong *plVar1;
  int *piVar2;
  char *pcVar3;
  char cVar4;
  undefined4 uVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  longlong lVar9;
  char *pcVar10;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  undefined4 uStack_a0;
  longlong *plStack_98;
  longlong *plStack_90;
  undefined8 uStack_88;
  char cStack_80;
  undefined7 uStack_7f;
  longlong lStack_70;
  ulonglong uStack_68;
  undefined8 auStack_60 [3];
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  if ((param_2 == (char *)0x0) || (param_3 == 0)) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      uStack_a8 = 0x523;
      FUN_18057a4b0(uVar7,4,&UNK_1807d5da8,&UNK_1807d5dd8);
    }
    goto code_r0x0001805d7090;
  }
  cVar4 = FUN_18057a5b0(0);
  if (cVar4 != '\0') {
    uVar7 = FUN_18057a310();
    uStack_a8 = 0x526;
    FUN_18057a4b0(uVar7,0,&UNK_1807d5d80,&UNK_1807d5dd8);
  }
  uStack_68 = 0xf;
  lStack_70 = 0;
  cStack_80 = '\0';
  if (*param_2 != '\0') {
    lVar9 = -1;
    do {
      lVar9 = lVar9 + 1;
    } while (param_2[lVar9] != '\0');
  }
  FUN_180577de0(&cStack_80,param_2);
  if (lStack_70 != 0) {
    pcVar10 = &cStack_80;
    if (0xf < uStack_68) {
      pcVar10 = (char *)CONCAT71(uStack_7f,cStack_80);
    }
    pcVar10 = pcVar10 + lStack_70;
    pcVar3 = &cStack_80;
    if (0xf < uStack_68) {
      pcVar3 = (char *)CONCAT71(uStack_7f,cStack_80);
    }
    for (; pcVar3 < pcVar10; pcVar3 = pcVar3 + 1) {
      lVar9 = memchr(&UNK_1807cd240,(int)*pcVar3,3);
      if (lVar9 != 0) {
        pcVar10 = &cStack_80;
        if (0xf < uStack_68) {
          pcVar10 = (char *)CONCAT71(uStack_7f,cStack_80);
        }
        lVar9 = (longlong)pcVar3 - (longlong)pcVar10;
        goto code_r0x0001805d6f1b;
      }
    }
  }
  lVar9 = -1;
code_r0x0001805d6f1b:
  puVar8 = (undefined8 *)FUN_1805815f0(&cStack_80,auStack_60,0,lVar9);
  if (0xf < (ulonglong)puVar8[3]) {
    puVar8 = (undefined8 *)*puVar8;
  }
  uVar5 = atoi(puVar8);
  if (0xf < uStack_48) {
    __3_YAXPEAX_Z(auStack_60[0]);
  }
  FUN_1805d6520(param_1,&plStack_98,uVar5);
  if (plStack_98 == (longlong *)0x0) {
    cVar4 = FUN_18057a5b0(3);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      uStack_a8 = 0x533;
      uStack_a0 = uVar5;
      FUN_18057a4b0(uVar7,3,&UNK_1807d5c30,&UNK_1807d5dd8);
    }
code_r0x0001805d6fe3:
    if (plStack_90 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_90 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      iVar6 = (int)*plVar1;
      UNLOCK();
code_r0x0001805d6ff0:
      plVar1 = plStack_90;
      if (iVar6 == 0) {
        (**(code **)*plStack_90)(plStack_90);
        LOCK();
        piVar2 = (int *)((longlong)plVar1 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_90 + 8))();
        }
      }
    }
  }
  else {
    iVar6 = FUN_1805e2af0(param_1);
    if (iVar6 == 0) {
      (**(code **)(*plStack_98 + 0xa0))(plStack_98,param_2,(longlong)param_3);
      goto code_r0x0001805d6fe3;
    }
    if (plStack_90 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_90 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      iVar6 = (int)*plVar1;
      UNLOCK();
      goto code_r0x0001805d6ff0;
    }
  }
  if (0xf < uStack_68) {
    __3_YAXPEAX_Z(CONCAT71(uStack_7f,cStack_80));
  }
  cVar4 = FUN_18057a5b0(0);
  if (cVar4 != '\0') {
    uVar7 = FUN_18057a310();
    uStack_a8 = 0x546;
    FUN_18057a4b0(uVar7,0,&UNK_1807d5d58,&UNK_1807d5dd8);
  }
code_r0x0001805d7090:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_c8);
  return;
}

