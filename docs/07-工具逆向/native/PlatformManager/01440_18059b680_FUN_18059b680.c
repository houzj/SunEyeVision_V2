
/* WARNING: Removing unreachable block (ram,0x00018059b9d2) */
/* WARNING: Removing unreachable block (ram,0x00018059b9d7) */
/* WARNING: Removing unreachable block (ram,0x00018059b9e0) */
/* WARNING: Removing unreachable block (ram,0x00018059ba0e) */
/* WARNING: Removing unreachable block (ram,0x00018059ba18) */
/* WARNING: Removing unreachable block (ram,0x00018059ba1e) */
/* WARNING: Removing unreachable block (ram,0x00018059ba2b) */
/* WARNING: Removing unreachable block (ram,0x00018059b9ea) */
/* WARNING: Removing unreachable block (ram,0x00018059b9f6) */
/* WARNING: Removing unreachable block (ram,0x00018059ba00) */
/* WARNING: Removing unreachable block (ram,0x00018059ba0c) */
/* WARNING: Removing unreachable block (ram,0x00018059ba2e) */
/* WARNING: Removing unreachable block (ram,0x00018059b84b) */
/* WARNING: Removing unreachable block (ram,0x00018059b850) */
/* WARNING: Removing unreachable block (ram,0x00018059b859) */
/* WARNING: Removing unreachable block (ram,0x00018059b87e) */
/* WARNING: Removing unreachable block (ram,0x00018059b888) */
/* WARNING: Removing unreachable block (ram,0x00018059b88e) */
/* WARNING: Removing unreachable block (ram,0x00018059b89b) */
/* WARNING: Removing unreachable block (ram,0x00018059b863) */
/* WARNING: Removing unreachable block (ram,0x00018059b870) */
/* WARNING: Removing unreachable block (ram,0x00018059b87c) */
/* WARNING: Removing unreachable block (ram,0x00018059b89e) */

int FUN_18059b680(undefined8 param_1,int param_2,int param_3,undefined8 param_4)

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
  longlong lStack_70;
  undefined8 uStack_68;
  undefined8 *puStack_60;
  undefined8 uStack_58;
  
  aiStackX_10[0] = param_2;
  iStackX_18 = param_3;
  uStackX_20 = param_4;
  if ((param_2 - 21000U < 999) && (param_3 - 21000U < 999)) {
    uStack_58 = 0;
    puVar7 = (undefined8 *)FUN_1805a18b0(param_1,0,0);
    puStack_60 = puVar7;
    lVar8 = FUN_1805a2b50();
    uStack_58 = 1;
    puVar7[1] = lVar8;
    **(longlong **)(lVar8 + 8) = lVar8;
    lStack_70 = 0;
    uStack_68 = 0;
    lStack_70 = FUN_1805a1d40();
    ppuVar9 = (undefined8 **)FUN_18059f550(&lStack_70,aiStackX_10);
    if (ppuVar9 != &puStack_60) {
      FUN_1805a2030(ppuVar9,*puVar7,puVar7);
    }
    uVar10 = FUN_1805d32d0();
    iVar6 = FUN_1805ec1b0(uVar10,&lStack_70);
    if (iVar6 != 0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar10 = FUN_18057a310();
        FUN_18057a4b0(uVar10,4,&UNK_1807ccf20,&UNK_1807ccf50,0x2c5,aiStackX_10[0],param_3);
      }
      cVar5 = *(char *)((longlong)*(longlong **)(lStack_70 + 8) + 0x19);
      plVar4 = *(longlong **)(lStack_70 + 8);
      while (cVar5 == '\0') {
        FUN_1805a1ad0(&lStack_70,plVar4[2]);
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
      *(longlong *)(lStack_70 + 8) = lStack_70;
      *(longlong *)lStack_70 = lStack_70;
      *(longlong *)(lStack_70 + 0x10) = lStack_70;
      uStack_68 = 0;
      __3_YAXPEAX_Z(lStack_70);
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
      FUN_18057a4b0(uVar10,2,&UNK_1807ccef8,&UNK_1807ccf50,0x2c8,aiStackX_10[0],param_3);
    }
    cVar5 = *(char *)((longlong)*(longlong **)(lStack_70 + 8) + 0x19);
    plVar4 = *(longlong **)(lStack_70 + 8);
    while (cVar5 == '\0') {
      FUN_1805a1ad0(&lStack_70,plVar4[2]);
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
    *(longlong *)(lStack_70 + 8) = lStack_70;
    *(longlong *)lStack_70 = lStack_70;
    *(longlong *)(lStack_70 + 0x10) = lStack_70;
    uStack_68 = 0;
    __3_YAXPEAX_Z(lStack_70);
    puVar3 = (undefined8 *)*puVar7;
    *puVar7 = puVar7;
    puVar7[1] = puVar7;
    while (puVar3 != puVar7) {
      puVar3 = (undefined8 *)*puVar3;
      __3_YAXPEAX_Z();
    }
    __3_YAXPEAX_Z(puVar7);
  }
  uVar10 = uStackX_20;
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  iVar6 = FUN_1805ec1b0(0x180879580,uVar10);
  if ((iVar6 != 0) && (cVar5 = FUN_18057a5b0(4), cVar5 != '\0')) {
    uVar10 = FUN_18057a310();
    FUN_18057a4b0(uVar10,4,&UNK_1807ccf78,&UNK_1807ccf50,0x2ce,param_3);
  }
  return iVar6;
}

