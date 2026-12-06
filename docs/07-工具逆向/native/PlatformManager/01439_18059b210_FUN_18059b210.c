
/* WARNING: Removing unreachable block (ram,0x00018059b56a) */
/* WARNING: Removing unreachable block (ram,0x00018059b570) */
/* WARNING: Removing unreachable block (ram,0x00018059b579) */
/* WARNING: Removing unreachable block (ram,0x00018059b59e) */
/* WARNING: Removing unreachable block (ram,0x00018059b5a8) */
/* WARNING: Removing unreachable block (ram,0x00018059b5ae) */
/* WARNING: Removing unreachable block (ram,0x00018059b5bb) */
/* WARNING: Removing unreachable block (ram,0x00018059b583) */
/* WARNING: Removing unreachable block (ram,0x00018059b590) */
/* WARNING: Removing unreachable block (ram,0x00018059b59c) */
/* WARNING: Removing unreachable block (ram,0x00018059b5be) */
/* WARNING: Removing unreachable block (ram,0x00018059b3db) */
/* WARNING: Removing unreachable block (ram,0x00018059b3e0) */
/* WARNING: Removing unreachable block (ram,0x00018059b3e9) */
/* WARNING: Removing unreachable block (ram,0x00018059b40e) */
/* WARNING: Removing unreachable block (ram,0x00018059b418) */
/* WARNING: Removing unreachable block (ram,0x00018059b41e) */
/* WARNING: Removing unreachable block (ram,0x00018059b42b) */
/* WARNING: Removing unreachable block (ram,0x00018059b3f3) */
/* WARNING: Removing unreachable block (ram,0x00018059b400) */
/* WARNING: Removing unreachable block (ram,0x00018059b40c) */
/* WARNING: Removing unreachable block (ram,0x00018059b42e) */

int FUN_18059b210(longlong *param_1,int param_2,int param_3,undefined8 param_4)

{
  longlong *plVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 *puVar7;
  longlong lVar8;
  undefined8 **ppuVar9;
  undefined8 uVar10;
  longlong *plVar11;
  int aiStackX_10 [2];
  int iStackX_18;
  undefined8 uStackX_20;
  undefined8 *puStack_70;
  undefined8 uStack_68;
  longlong lStack_60;
  undefined8 uStack_58;
  
  aiStackX_10[0] = param_2;
  iStackX_18 = param_3;
  uStackX_20 = param_4;
  if ((param_2 - 21000U < 999) && (param_3 - 21000U < 999)) {
    uStack_68 = 0;
    puVar7 = (undefined8 *)FUN_1805a18b0(param_1,0,0);
    puStack_70 = puVar7;
    lVar8 = FUN_1805a2b50();
    uStack_68 = 1;
    puVar7[1] = lVar8;
    **(longlong **)(lVar8 + 8) = lVar8;
    lStack_60 = 0;
    uStack_58 = 0;
    lStack_60 = FUN_1805a1d40();
    ppuVar9 = (undefined8 **)FUN_18059f550(&lStack_60,aiStackX_10);
    if (ppuVar9 != &puStack_70) {
      FUN_1805a2030(ppuVar9,*puVar7,puVar7);
    }
    uVar10 = (**(code **)(*param_1 + 0x60))(param_1);
    iVar6 = FUN_180698770(uVar10,&lStack_60);
    if (iVar6 != 0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar10 = FUN_18057a310();
        FUN_18057a4b0(uVar10,4,&UNK_1807ccf20,&UNK_1807ccea8,0x2a7,aiStackX_10[0],param_3);
      }
      cVar5 = *(char *)((longlong)*(longlong **)(lStack_60 + 8) + 0x19);
      plVar4 = *(longlong **)(lStack_60 + 8);
      while (cVar5 == '\0') {
        FUN_1805a1ad0(&lStack_60,plVar4[2]);
        plVar1 = (longlong *)*plVar4;
        plVar2 = (longlong *)plVar4[5];
        plVar11 = (longlong *)*plVar2;
        *plVar2 = (longlong)plVar2;
        *(longlong *)(plVar4[5] + 8) = plVar4[5];
        plVar4[6] = 0;
        if (plVar11 != (longlong *)plVar4[5]) {
          do {
            plVar11 = (longlong *)*plVar11;
            __3_YAXPEAX_Z();
          } while (plVar11 != (longlong *)plVar4[5]);
        }
        __3_YAXPEAX_Z(plVar4[5]);
        __3_YAXPEAX_Z(plVar4);
        plVar4 = plVar1;
        cVar5 = *(char *)((longlong)plVar1 + 0x19);
      }
      *(longlong *)(lStack_60 + 8) = lStack_60;
      *(longlong *)lStack_60 = lStack_60;
      *(longlong *)(lStack_60 + 0x10) = lStack_60;
      uStack_58 = 0;
      __3_YAXPEAX_Z(lStack_60);
      puVar3 = (undefined8 *)*puVar7;
      *puVar7 = puVar7;
      puVar7[1] = puVar7;
      while (puVar3 != puVar7) {
        puVar3 = (undefined8 *)*puVar3;
        __3_YAXPEAX_Z();
      }
      __3_YAXPEAX_Z(puVar7);
      return iVar6;
    }
    cVar5 = FUN_18057a5b0(2);
    if (cVar5 != '\0') {
      uVar10 = FUN_18057a310();
      FUN_18057a4b0(uVar10,2,&UNK_1807ccef8,&UNK_1807ccea8,0x2aa,aiStackX_10[0],param_3);
    }
    cVar5 = *(char *)((longlong)*(longlong **)(lStack_60 + 8) + 0x19);
    plVar4 = *(longlong **)(lStack_60 + 8);
    param_4 = uStackX_20;
    while (uStackX_20 = param_4, cVar5 == '\0') {
      FUN_1805a1ad0(&lStack_60,plVar4[2]);
      plVar1 = (longlong *)*plVar4;
      plVar2 = (longlong *)plVar4[5];
      plVar11 = (longlong *)*plVar2;
      *plVar2 = (longlong)plVar2;
      *(longlong *)(plVar4[5] + 8) = plVar4[5];
      plVar4[6] = 0;
      if (plVar11 != (longlong *)plVar4[5]) {
        do {
          plVar11 = (longlong *)*plVar11;
          __3_YAXPEAX_Z();
        } while (plVar11 != (longlong *)plVar4[5]);
      }
      __3_YAXPEAX_Z(plVar4[5]);
      __3_YAXPEAX_Z(plVar4);
      plVar4 = plVar1;
      param_4 = uStackX_20;
      cVar5 = *(char *)((longlong)plVar1 + 0x19);
    }
    *(longlong *)(lStack_60 + 8) = lStack_60;
    *(longlong *)lStack_60 = lStack_60;
    *(longlong *)(lStack_60 + 0x10) = lStack_60;
    uStack_58 = 0;
    __3_YAXPEAX_Z(lStack_60);
    puVar3 = (undefined8 *)*puVar7;
    *puVar7 = puVar7;
    puVar7[1] = puVar7;
    while (puVar3 != puVar7) {
      puVar3 = (undefined8 *)*puVar3;
      __3_YAXPEAX_Z();
    }
    __3_YAXPEAX_Z(puVar7);
  }
  uVar10 = (**(code **)(*param_1 + 0x60))(param_1);
  iVar6 = FUN_180698770(uVar10,param_4);
  if ((iVar6 != 0) && (cVar5 = FUN_18057a5b0(4), cVar5 != '\0')) {
    uVar10 = FUN_18057a310();
    FUN_18057a4b0(uVar10,4,&UNK_1807ccf78,&UNK_1807ccea8,0x2b0,param_3);
  }
  return iVar6;
}

