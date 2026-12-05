
undefined1 * FUN_1800019b0(longlong param_1,int param_2,int param_3)

{
  bool bVar1;
  int iVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong lVar5;
  undefined1 *puVar6;
  undefined2 *puVar7;
  undefined2 *puVar8;
  longlong lVar9;
  longlong *plVar10;
  int iVar11;
  int iVar12;
  longlong *plVar13;
  int iVar14;
  undefined1 *puStackX_8;
  
  plVar3 = *(longlong **)(param_1 + 0x10);
  bVar1 = false;
  puStackX_8 = (undefined1 *)0x0;
  iVar14 = 5;
  iVar12 = 0;
  if (plVar3 == (longlong *)0x0) {
code_r0x000180001b56:
    puVar6 = (undefined1 *)(*pcRam00000001808521f8)(3);
    if (puVar6 != (undefined1 *)0x0) {
      func_0x0001807466a6(puVar6,&UNK_180776674);
    }
    return puVar6;
  }
  do {
    iVar11 = iVar12;
    plVar3 = (longlong *)*plVar3;
    iVar12 = iVar11 + 1;
  } while (plVar3 != (longlong *)0x0);
  if (iVar12 == 0) goto code_r0x000180001b56;
  lVar9 = (longlong)iVar12;
  plVar3 = (longlong *)(*pcRam00000001808521f8)(lVar9 << 3);
  if (plVar3 == (longlong *)0x0) {
    return (undefined1 *)0x0;
  }
  func_0x000180746610(plVar3,0,lVar9 << 3);
  plVar10 = *(longlong **)(param_1 + 0x10);
  plVar13 = plVar3;
  if (plVar10 == (longlong *)0x0) {
code_r0x000180001a8f:
    puStackX_8 = (undefined1 *)(*pcRam00000001808521f8)((longlong)iVar14);
    if (puStackX_8 != (undefined1 *)0x0) goto code_r0x000180001aaa;
  }
  else {
    do {
      if (bVar1) goto code_r0x000180001aa5;
      lVar4 = FUN_180001ec4(plVar10,param_2 + 1,param_3);
      *plVar13 = lVar4;
      if (lVar4 == 0) {
        bVar1 = true;
      }
      else {
        iVar2 = func_0x00018074668e(lVar4);
        iVar14 = (uint)(param_3 != 0) + iVar14 + 2 + iVar2;
      }
      plVar10 = (longlong *)*plVar10;
      plVar13 = plVar13 + 1;
    } while (plVar10 != (longlong *)0x0);
    if (!bVar1) goto code_r0x000180001a8f;
  }
code_r0x000180001aa5:
  bVar1 = true;
code_r0x000180001aaa:
  if (bVar1) {
    lVar4 = 0;
    if (0 < iVar12) {
      do {
        if (plVar3[lVar4] != 0) {
          (*pcRam0000000180852200)();
        }
        lVar4 = lVar4 + 1;
      } while (lVar4 < lVar9);
    }
    (*pcRam0000000180852200)(plVar3);
    return (undefined1 *)0x0;
  }
  puVar8 = (undefined2 *)(puStackX_8 + 1);
  iVar14 = 0;
  lVar4 = 0;
  *puStackX_8 = 0x5b;
  *(undefined1 *)puVar8 = 0;
  if (0 < iVar12) {
    do {
      func_0x0001807466a6(puVar8,plVar3[lVar4]);
      lVar5 = func_0x00018074668e(plVar3[lVar4]);
      puVar7 = (undefined2 *)((longlong)puVar8 + lVar5);
      puVar8 = puVar7;
      if (iVar14 != iVar11) {
        *(undefined1 *)puVar7 = 0x2c;
        puVar8 = (undefined2 *)((longlong)puVar7 + 1);
        if (param_3 != 0) {
          *(undefined1 *)puVar8 = 0x20;
          puVar8 = puVar7 + 1;
        }
        *(undefined1 *)puVar8 = 0;
      }
      (*pcRam0000000180852200)(plVar3[lVar4]);
      lVar4 = lVar4 + 1;
      iVar14 = iVar14 + 1;
    } while (lVar4 < lVar9);
  }
  (*pcRam0000000180852200)(plVar3);
  *puVar8 = 0x5d;
  return puStackX_8;
}

