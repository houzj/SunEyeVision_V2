
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805dcff0(undefined8 param_1,int param_2,char *param_3,int param_4)

{
  int *piVar1;
  longlong *plVar2;
  ulonglong uVar3;
  longlong *plVar4;
  bool bVar5;
  longlong *plVar6;
  ulonglong uVar7;
  char cVar8;
  uint uVar9;
  undefined8 uVar10;
  longlong *plVar11;
  undefined1 *puVar12;
  longlong lVar13;
  ulonglong uVar14;
  undefined1 auStack_f8 [32];
  undefined4 uStack_d8;
  int iStack_d0;
  char *pcStack_c8;
  int iStack_b8;
  longlong *plStack_b0;
  undefined8 uStack_a8;
  longlong lStack_a0;
  longlong *plStack_98;
  undefined8 uStack_90;
  undefined *puStack_88;
  undefined8 uStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  ulonglong uStack_68;
  ulonglong uStack_60;
  ulonglong uStack_58;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  iStack_b8 = param_4;
  uStack_90 = param_1;
  if ((param_3 == (char *)0x0) || (param_4 < 1)) {
    cVar8 = FUN_18057a5b0(4);
    if (cVar8 != '\0') {
      uVar10 = FUN_18057a310();
      uStack_d8 = 0xd3f;
      FUN_18057a4b0(uVar10,4,&UNK_1807d72b8,&UNK_1807d72d0);
    }
  }
  else {
    puStack_88 = &UNK_1807ea4f0;
    uStack_60 = 0xf;
    lVar13 = 0;
    uStack_68 = 0;
    uStack_78 = 0;
    if (*param_3 != '\0') {
      lVar13 = -1;
      do {
        lVar13 = lVar13 + 1;
      } while (param_3[lVar13] != '\0');
    }
    FUN_180577de0(&uStack_78,param_3,lVar13);
    uStack_a8 = 0;
    plStack_b0 = (longlong *)FUN_1805a1950(&plStack_b0,0,0);
    FUN_18069e710();
    FUN_18069e250(&puStack_88,&plStack_b0);
    uVar7 = uStack_68;
    plVar6 = plStack_b0;
    plVar2 = (longlong *)*plStack_b0;
    for (plVar4 = plVar2; plVar4 != plVar6; plVar4 = (longlong *)*plVar4) {
      plVar11 = plVar4 + 2;
      puVar12 = &uStack_78;
      if (0xf < uStack_60) {
        puVar12 = (undefined1 *)CONCAT71(uStack_77,uStack_78);
      }
      uVar3 = plVar4[4];
      if (0xf < (ulonglong)plVar4[5]) {
        plVar11 = (longlong *)*plVar11;
      }
      uVar14 = uVar7;
      if (uVar3 < uVar7) {
        uVar14 = uVar3;
      }
      if (uVar14 == 0) {
        uVar9 = 0;
      }
      else {
        uVar9 = func_0x00018074660a(plVar11,puVar12);
      }
      if (uVar9 == 0) {
        if (uVar3 < uVar7) {
          uVar9 = 0xffffffff;
        }
        else {
          uVar9 = (uint)(uVar3 != uVar7);
        }
      }
      if (uVar9 == 0) {
        if (plVar4 != plVar6) {
          bVar5 = true;
          goto code_r0x0001805dd15c;
        }
        break;
      }
    }
    bVar5 = false;
code_r0x0001805dd15c:
    *plVar6 = (longlong)plVar6;
    plVar6[1] = (longlong)plVar6;
    while (plVar2 != plVar6) {
      plVar4 = (longlong *)*plVar2;
      if (0xf < (ulonglong)plVar2[5]) {
        __3_YAXPEAX_Z(plVar2[2]);
      }
      plVar2[5] = 0xf;
      plVar2[4] = 0;
      *(undefined1 *)(plVar2 + 2) = 0;
      __3_YAXPEAX_Z(plVar2);
      plVar2 = plVar4;
    }
    __3_YAXPEAX_Z(plVar6);
    if (0xf < uStack_60) {
      __3_YAXPEAX_Z(CONCAT71(uStack_77,uStack_78));
    }
    uVar10 = uStack_90;
    if (bVar5) {
      cVar8 = FUN_18057a5b0(4);
      if (cVar8 != '\0') {
        uVar10 = FUN_18057a310();
        uStack_d8 = 0xd46;
        iStack_d0 = param_2;
        pcStack_c8 = param_3;
        FUN_18057a4b0(uVar10,4,&UNK_1807d73a8,&UNK_1807d72d0);
      }
    }
    else if (param_2 < 10000) {
      cVar8 = FUN_18057a5b0(4);
      if (cVar8 != '\0') {
        uVar10 = FUN_18057a310();
        uStack_d8 = 0xd4d;
        iStack_d0 = param_2;
        FUN_18057a4b0(uVar10,4,&UNK_1807d7370,&UNK_1807d72d0);
      }
    }
    else {
      FUN_1805dd580(uStack_90,&lStack_a0,param_2);
      if (lStack_a0 == 0) {
        cVar8 = FUN_18057a5b0(4);
        if (cVar8 != '\0') {
          uVar10 = FUN_18057a310();
          uStack_d8 = 0xd54;
          iStack_d0 = param_2;
          FUN_18057a4b0(uVar10,4,&UNK_1807d7338,&UNK_1807d72d0);
        }
      }
      else {
        (**(code **)(*(longlong *)(lStack_a0 + 0x218) + 0x40))(lStack_a0 + 0x218,param_3);
        uStack_d8 = (**(code **)(*(longlong *)(lStack_a0 + 0x218) + 0x28))(lStack_a0 + 0x218);
        FUN_1805df1b0(uVar10,param_2,param_3,iStack_b8);
      }
      plVar2 = plStack_98;
      if (plStack_98 != (longlong *)0x0) {
        LOCK();
        plVar4 = plStack_98 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*plStack_98)(plStack_98);
          LOCK();
          piVar1 = (int *)((longlong)plVar2 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_98 + 8))();
          }
        }
      }
    }
  }
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_f8);
  return;
}

