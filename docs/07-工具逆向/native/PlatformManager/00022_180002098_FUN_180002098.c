
undefined1 * FUN_180002098(longlong param_1,uint param_2,int param_3)

{
  bool bVar1;
  int iVar2;
  int iVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  longlong lVar8;
  longlong *plVar9;
  undefined2 *puVar10;
  undefined1 *puVar11;
  undefined1 *puVar12;
  uint uVar13;
  int iVar14;
  int iVar15;
  longlong *plVar16;
  int iStackX_8;
  undefined1 *puStack_50;
  
  bVar1 = false;
  puStack_50 = (undefined1 *)0x0;
  plVar4 = *(longlong **)(param_1 + 0x10);
  iStackX_8 = 7;
  iVar15 = 0;
  if (plVar4 != (longlong *)0x0) {
    do {
      iVar14 = iVar15;
      plVar4 = (longlong *)*plVar4;
      iVar15 = iVar14 + 1;
    } while (plVar4 != (longlong *)0x0);
    if (iVar15 != 0) {
      lVar8 = (longlong)iVar15 << 3;
      plVar4 = (longlong *)(*pcRam00000001808521f8)(lVar8);
      if (plVar4 == (longlong *)0x0) {
        return (undefined1 *)0x0;
      }
      lVar5 = (*pcRam00000001808521f8)(lVar8);
      if (lVar5 == 0) goto code_r0x000180002130;
      func_0x000180746610(plVar4,0,lVar8);
      func_0x000180746610(lVar5,0,lVar8);
      plVar9 = *(longlong **)(param_1 + 0x10);
      uVar13 = param_2 + 1;
      if (param_3 != 0) {
        iStackX_8 = param_2 + 8;
      }
      if (plVar9 == (longlong *)0x0) {
code_r0x000180002230:
        puStack_50 = (undefined1 *)(*pcRam00000001808521f8)((longlong)iStackX_8);
        if (puStack_50 == (undefined1 *)0x0) goto code_r0x0001800022a0;
      }
      else {
        bVar1 = false;
        plVar16 = plVar4;
        do {
          lVar8 = FUN_18000178c(plVar9[7]);
          *(longlong *)((lVar5 - (longlong)plVar4) + (longlong)plVar16) = lVar8;
          lVar6 = FUN_180001ec4(plVar9,uVar13,param_3);
          *plVar16 = lVar6;
          plVar16 = plVar16 + 1;
          if ((lVar8 == 0) || (lVar6 == 0)) {
            bVar1 = true;
          }
          else {
            iVar2 = func_0x00018074668e(lVar6);
            iVar3 = func_0x00018074668e(lVar8);
            iStackX_8 = (-(uint)(param_3 != 0) & param_2 + 3) + iStackX_8 + 2 + iVar2 + iVar3;
          }
          plVar9 = (longlong *)*plVar9;
        } while (plVar9 != (longlong *)0x0);
        if (!bVar1) goto code_r0x000180002230;
code_r0x0001800022a0:
        bVar1 = true;
      }
      lVar8 = (longlong)iVar15;
      if (bVar1) {
        if (0 < lVar8) {
          plVar9 = plVar4;
          do {
            if (*(longlong *)((longlong)plVar9 + (lVar5 - (longlong)plVar4)) != 0) {
              (*pcRam0000000180852200)();
            }
            if (*plVar9 != 0) {
              (*pcRam0000000180852200)();
            }
            plVar9 = plVar9 + 1;
            lVar8 = lVar8 + -1;
          } while (lVar8 != 0);
        }
        (*pcRam0000000180852200)(lVar5);
code_r0x000180002130:
        (*pcRam0000000180852200)(plVar4);
        return (undefined1 *)0x0;
      }
      *puStack_50 = 0x7b;
      puVar10 = (undefined2 *)(puStack_50 + 1);
      if (param_3 != 0) {
        *(undefined1 *)puVar10 = 10;
        puVar10 = (undefined2 *)(puStack_50 + 2);
      }
      iStackX_8 = 0;
      *(undefined1 *)puVar10 = 0;
      if (0 < lVar8) {
        lVar6 = lVar5 - (longlong)plVar4;
        plVar9 = plVar4;
        do {
          if ((param_3 != 0) && (0 < (int)uVar13)) {
            func_0x000180746610(puVar10,9,uVar13);
            puVar10 = (undefined2 *)((longlong)puVar10 + (ulonglong)uVar13);
          }
          func_0x0001807466a6(puVar10,*(undefined8 *)((longlong)plVar9 + lVar6));
          lVar7 = func_0x00018074668e(*(undefined8 *)((longlong)plVar9 + lVar6));
          puVar11 = (undefined1 *)((longlong)puVar10 + lVar7);
          *puVar11 = 0x3a;
          puVar12 = puVar11 + 1;
          if (param_3 != 0) {
            *puVar12 = 9;
            puVar12 = puVar11 + 2;
          }
          func_0x0001807466a6(puVar12,*plVar9);
          lVar7 = func_0x00018074668e(*plVar9);
          puVar10 = (undefined2 *)(puVar12 + lVar7);
          if (iStackX_8 != iVar14) {
            *(undefined1 *)puVar10 = 0x2c;
            puVar10 = (undefined2 *)((longlong)puVar10 + 1);
          }
          if (param_3 != 0) {
            *(undefined1 *)puVar10 = 10;
            puVar10 = (undefined2 *)((longlong)puVar10 + 1);
          }
          *(undefined1 *)puVar10 = 0;
          (*pcRam0000000180852200)(*(undefined8 *)((longlong)plVar9 + lVar6));
          (*pcRam0000000180852200)(*plVar9);
          iStackX_8 = iStackX_8 + 1;
          plVar9 = plVar9 + 1;
          lVar8 = lVar8 + -1;
        } while (lVar8 != 0);
      }
      (*pcRam0000000180852200)(lVar5);
      (*pcRam0000000180852200)(plVar4);
      if ((param_3 != 0) && (0 < (int)param_2)) {
        func_0x000180746610(puVar10,9,param_2);
        puVar10 = (undefined2 *)((longlong)puVar10 + (ulonglong)param_2);
      }
      goto code_r0x000180002413;
    }
  }
  iVar15 = 3;
  if (param_3 != 0) {
    iVar15 = param_2 + 4;
  }
  puStack_50 = (undefined1 *)(*pcRam00000001808521f8)((longlong)iVar15);
  if (puStack_50 == (undefined1 *)0x0) {
    return (undefined1 *)0x0;
  }
  *puStack_50 = 0x7b;
  puVar10 = (undefined2 *)(puStack_50 + 1);
  if (param_3 != 0) {
    *(undefined1 *)puVar10 = 10;
    puVar10 = (undefined2 *)(puStack_50 + 2);
    param_2 = param_2 - 1;
    if (0 < (int)param_2) {
      func_0x000180746610(puVar10,9,param_2);
      puVar10 = (undefined2 *)((longlong)puVar10 + (ulonglong)param_2);
    }
  }
code_r0x000180002413:
  *puVar10 = 0x7d;
  return puStack_50;
}

