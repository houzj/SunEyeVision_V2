
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b5e00(longlong *param_1,undefined8 *param_2,longlong param_3)

{
  int *piVar1;
  char cVar2;
  int iVar3;
  longlong lVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  longlong *plVar9;
  longlong *plVar10;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar11;
  undefined1 auStack_a8 [32];
  undefined4 uStack_88;
  longlong *plStack_80;
  longlong *plStack_78;
  undefined8 uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  plStack_78 = param_1;
  if (param_1 != (longlong *)0x0) {
    *(undefined1 *)(param_1 + 9) = 1;
    EnterCriticalSection(param_1 + 4);
  }
  plVar8 = *(longlong **)param_1[2];
  while (plVar8 != (longlong *)param_1[2]) {
    plVar9 = plVar8 + 4;
    puVar7 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      puVar7 = (undefined8 *)*param_2;
    }
    lVar4 = FUN_1805820d0(plVar9,puVar7,0,param_2[2]);
    if (lVar4 != -1) {
      cVar2 = FUN_18057a5b0(2);
      if (cVar2 != '\0') {
        plVar10 = plVar9;
        if (0xf < (ulonglong)plVar8[7]) {
          plVar10 = (longlong *)*plVar9;
        }
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          uRam0000000180879368 = 0;
          uRam0000000180879370 = 0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        uStack_88 = 0x130;
        plStack_80 = plVar10;
        FUN_18057a4b0(0x180879360,2,&UNK_1807ed7e8,&UNK_1807ed778);
      }
      uStack_50 = 0xf;
      uStack_58 = 0;
      uStack_68 = 0;
      iVar3 = FUN_1806aaa50(plVar8[8],&uStack_68);
      if (iVar3 == 0) {
        lVar4 = FUN_180571630(param_3);
        if (lVar4 == 0) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            uVar5 = FUN_18057a310();
            uStack_88 = 0x13b;
            FUN_18057a4b0(uVar5,4,&UNK_1807ed1d8,&UNK_1807ed778);
          }
          if (0xf < uStack_50) {
            __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
          }
          if (param_1 != (longlong *)0x0) {
            LeaveCriticalSection(param_1 + 4);
            *(undefined1 *)(param_1 + 9) = 0;
          }
          goto code_r0x0001806b6458;
        }
        *(uint *)(lVar4 + 0x10) = *(uint *)(lVar4 + 0x10) | 1;
        plVar10 = *(longlong **)(lVar4 + 0x18);
        if (plVar10 == plRam000000018085ce30) {
          FUN_180571410(lVar4 + 0x18,plVar9);
        }
        else if (plVar10 != plVar9) {
          FUN_180577f30(plVar10,plVar9,0,0xffffffffffffffff);
        }
        *(uint *)(lVar4 + 0x10) = *(uint *)(lVar4 + 0x10) | 2;
        plVar9 = *(longlong **)(lVar4 + 0x20);
        if (plVar9 == plRam000000018085ce30) {
          FUN_180571410(lVar4 + 0x20,&uStack_68);
        }
        else if (plVar9 != (longlong *)&uStack_68) {
          FUN_180577f30(plVar9,&uStack_68,0,0xffffffffffffffff);
        }
      }
      else {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          if (0xf < (ulonglong)plVar8[7]) {
            plVar9 = (longlong *)*plVar9;
          }
          uVar5 = FUN_18057a310();
          uStack_88 = 0x135;
          plStack_80 = plVar9;
          FUN_18057a4b0(uVar5,4,&UNK_1807ed7c0,&UNK_1807ed778);
        }
      }
      if (0xf < uStack_50) {
        __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
      }
    }
    if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
      plVar9 = (longlong *)plVar8[2];
      if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
        cVar2 = *(char *)(*plVar9 + 0x19);
        plVar8 = plVar9;
        plVar9 = (longlong *)*plVar9;
        while (cVar2 == '\0') {
          cVar2 = *(char *)(*plVar9 + 0x19);
          plVar8 = plVar9;
          plVar9 = (longlong *)*plVar9;
        }
      }
      else {
        cVar2 = *(char *)(plVar8[1] + 0x19);
        plVar10 = (longlong *)plVar8[1];
        plVar9 = plVar8;
        while ((plVar8 = plVar10, cVar2 == '\0' && (plVar9 == (longlong *)plVar8[2]))) {
          cVar2 = *(char *)(plVar8[1] + 0x19);
          plVar10 = (longlong *)plVar8[1];
          plVar9 = plVar8;
        }
      }
    }
  }
  lVar4 = (**(code **)(*param_1 + 0x28))();
  if (lVar4 == 0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        uRam0000000180879368 = 0;
        uRam0000000180879370 = 0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      uStack_88 = 0x145;
      FUN_18057a4b0(0x180879360,4,&UNK_1807ed5d0,&UNK_1807ed778);
    }
    if (param_1 != (longlong *)0x0) {
      LeaveCriticalSection(param_1 + 4);
      *(undefined1 *)(param_1 + 9) = 0;
    }
  }
  else {
    plVar8 = *(longlong **)(lVar4 + 0x28);
    if (plVar8 != (longlong *)0x0) {
      plVar8 = plVar8 + 1;
    }
    while( true ) {
      if (*(longlong *)(lVar4 + 0x28) == 0) {
        lVar6 = 0;
      }
      else {
        lVar6 = *(longlong *)(lVar4 + 0x28) + 8;
      }
      if (plVar8 == (longlong *)(lVar6 + (longlong)*(int *)(lVar4 + 0x20) * 8)) break;
      puVar7 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        puVar7 = (undefined8 *)*param_2;
      }
      lVar6 = FUN_1805820d0(*(undefined8 *)(*plVar8 + 0x18),puVar7,0,param_2[2]);
      if (lVar6 != -1) {
        piVar1 = *(int **)(param_3 + 0x28);
        if (piVar1 == (int *)0x0) {
code_r0x0001806b6241:
          uVar11 = func_0x0001806f5760(param_3 + 0x18,*(int *)(param_3 + 0x24) + 1);
code_r0x0001806b6250:
          **(int **)(param_3 + 0x28) = **(int **)(param_3 + 0x28) + 1;
          lVar6 = func_0x0001805790b0(uVar11,*(undefined8 *)(param_3 + 0x18));
          *(longlong *)(*(longlong *)(param_3 + 0x28) + 8 + (longlong)*(int *)(param_3 + 0x20) * 8)
               = lVar6;
          *(int *)(param_3 + 0x20) = *(int *)(param_3 + 0x20) + 1;
        }
        else {
          iVar3 = *(int *)(param_3 + 0x20);
          if (*piVar1 <= iVar3) {
            if ((piVar1 == (int *)0x0) ||
               (uVar11 = extraout_XMM0_Da, *piVar1 == *(int *)(param_3 + 0x24)))
            goto code_r0x0001806b6241;
            goto code_r0x0001806b6250;
          }
          lVar6 = *(longlong *)(piVar1 + (longlong)iVar3 * 2 + 2);
          *(int *)(param_3 + 0x20) = iVar3 + 1;
        }
        if (lVar6 == 0) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            if ((uRam00000001808793b0 & 1) == 0) {
              uRam00000001808793b0 = uRam00000001808793b0 | 1;
              uRam0000000180879360 = 1;
              uRam0000000180879368 = 0;
              uRam0000000180879370 = 0;
              uRam0000000180879378 = 0;
              uRam0000000180879380 = 0;
              uRam0000000180879388 = 0;
              uRam0000000180879390 = 0;
              uRam0000000180879398 = 0;
              uRam00000001808793a0 = 0;
              FUN_180745c88(&UNK_18075e4e0);
            }
            uStack_88 = 0x154;
            FUN_18057a4b0(0x180879360,4,&UNK_1807ed1d8,&UNK_1807ed778);
          }
          if (param_1 != (longlong *)0x0) {
            LeaveCriticalSection(param_1 + 4);
            *(undefined1 *)(param_1 + 9) = 0;
          }
          goto code_r0x0001806b6458;
        }
        cVar2 = FUN_18057a5b0(1);
        if (cVar2 != '\0') {
          plVar9 = *(longlong **)(*plVar8 + 0x18);
          if (0xf < (ulonglong)plVar9[3]) {
            plVar9 = (longlong *)*plVar9;
          }
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            uRam0000000180879368 = 0;
            uRam0000000180879370 = 0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          uStack_88 = 0x157;
          plStack_80 = plVar9;
          FUN_18057a4b0(0x180879360,1,&UNK_1807ed750,&UNK_1807ed778);
        }
        plVar9 = *(longlong **)(*plVar8 + 0x18);
        *(uint *)(lVar6 + 0x10) = *(uint *)(lVar6 + 0x10) | 1;
        if (*(longlong **)(lVar6 + 0x18) == plRam000000018085ce30) {
          FUN_180571410(lVar6 + 0x18);
        }
        else if (*(longlong **)(lVar6 + 0x18) != plVar9) {
          FUN_180577f30();
        }
        plVar9 = *(longlong **)(*plVar8 + 0x20);
        *(uint *)(lVar6 + 0x10) = *(uint *)(lVar6 + 0x10) | 2;
        if (*(longlong **)(lVar6 + 0x20) == plRam000000018085ce30) {
          FUN_180571410();
        }
        else if (*(longlong **)(lVar6 + 0x20) != plVar9) {
          FUN_180577f30();
        }
      }
      plVar8 = plVar8 + 1;
    }
    if (param_1 != (longlong *)0x0) {
      LeaveCriticalSection(param_1 + 4);
      *(undefined1 *)(param_1 + 9) = 0;
    }
  }
code_r0x0001806b6458:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_a8);
  return;
}

