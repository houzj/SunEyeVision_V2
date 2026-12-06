
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b7450(longlong *param_1,undefined4 param_2)

{
  int *piVar1;
  longlong lVar2;
  bool bVar3;
  char cVar4;
  int iVar5;
  longlong lVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined1 *puVar10;
  longlong *plVar11;
  undefined8 *puVar12;
  longlong *plVar13;
  ulonglong uVar14;
  longlong *plVar15;
  undefined4 uVar16;
  undefined1 auStack_b8 [32];
  undefined4 uStack_98;
  undefined4 uStack_90;
  longlong *plStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  longlong *plStack_70;
  undefined4 uStack_68;
  longlong *plStack_60;
  undefined8 uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  undefined8 uStack_40;
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  plVar13 = param_1 + 4;
  uStack_68 = param_2;
  plStack_60 = plVar13;
  if (plVar13 != (longlong *)0x0) {
    EnterCriticalSection(plVar13);
  }
  lVar6 = (**(code **)(*param_1 + 0x28))(param_1);
  if (lVar6 == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      uStack_98 = 0x254;
      FUN_18057a4b0(uVar7,4,&UNK_1807ed5d0,&UNK_1807edbe8);
    }
    if (plVar13 != (longlong *)0x0) {
      LeaveCriticalSection(plVar13);
    }
  }
  else {
    if (*(longlong *)(lVar6 + 0x28) == 0) {
      plVar13 = (longlong *)0x0;
    }
    else {
      plVar13 = (longlong *)(*(longlong *)(lVar6 + 0x28) + 8);
    }
    puVar12 = (undefined8 *)0x0;
    while( true ) {
      puVar9 = (undefined8 *)(*(longlong *)(lVar6 + 0x28) + 8);
      if (*(longlong *)(lVar6 + 0x28) == 0) {
        puVar9 = puVar12;
      }
      if ((plVar13 == puVar9 + *(int *)(lVar6 + 0x20)) || ((char)param_1[9] != '\0'))
      goto code_r0x0001806b7918;
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      cVar4 = FUN_1805a8fe0(0x180879460);
      if (cVar4 != '\0') break;
      if (uRam0000000180879270 < 0x32001) {
        bVar3 = false;
      }
      else {
        bVar3 = uRam0000000180879270 < *(ulonglong *)(*(longlong *)(*plVar13 + 0x20) + 0x10);
      }
      if (bVar3) {
        cVar4 = FUN_18057a5b0(2);
        if (cVar4 != '\0') {
          uVar7 = *(undefined8 *)(*(longlong *)(*plVar13 + 0x20) + 0x10);
          plVar11 = *(longlong **)(*plVar13 + 0x18);
          if (0xf < (ulonglong)plVar11[3]) {
            plVar11 = (longlong *)*plVar11;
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
          param_2 = uStack_68;
          uStack_90 = uStack_68;
          uStack_98 = 0x26a;
          plStack_88 = plVar11;
          uStack_80 = uVar7;
          FUN_18057a4b0(0x180879360,2,&UNK_1807ed718,&UNK_1807edbe8);
        }
        puVar8 = (undefined8 *)__2_YAPEAX_K_Z(0x40);
        puVar9 = puVar12;
        if (puVar8 != (undefined8 *)0x0) {
          *puVar8 = 0xffffffffffffffff;
          puVar8[1] = 0;
          puVar8[5] = 0xf;
          puVar8[4] = 0;
          *(undefined1 *)(puVar8 + 2) = 0;
          puVar8[7] = 0;
          puVar8[6] = 0x20000;
          puVar9 = puVar8;
        }
        uStack_78 = 0;
        plStack_70 = (longlong *)0x0;
        uVar16 = FUN_1806b8c20(&uStack_78,puVar9);
        FUN_1806b7280(uVar16,&uStack_50,param_2,*(undefined8 *)(*plVar13 + 0x18));
        plVar11 = *(longlong **)(*plVar13 + 0x20);
        plVar15 = plVar11;
        if (0xf < (ulonglong)plVar11[3]) {
          plVar15 = (longlong *)*plVar11;
        }
        puVar10 = &uStack_50;
        if (0xf < uStack_38) {
          puVar10 = (undefined1 *)CONCAT71(uStack_4f,uStack_50);
        }
        iVar5 = FUN_1806aad70(uStack_78,puVar10,plVar15,plVar11[2]);
        if (iVar5 != 0) {
          cVar4 = FUN_18057a5b0(4);
          if (cVar4 != '\0') {
            plVar13 = *(longlong **)(*plVar13 + 0x18);
            if (0xf < (ulonglong)plVar13[3]) {
              plVar13 = (longlong *)*plVar13;
            }
            uVar7 = FUN_18057a310();
            uStack_98 = 0x270;
            uStack_90 = param_2;
            plStack_88 = plVar13;
            FUN_18057a4b0(uVar7,4,&UNK_1807ed6e8,&UNK_1807edbe8);
          }
          if (0xf < uStack_38) {
            __3_YAXPEAX_Z(CONCAT71(uStack_4f,uStack_50));
          }
          plVar13 = plStack_70;
          uStack_38 = 0xf;
          uStack_40 = 0;
          uStack_50 = 0;
          if (plStack_70 != (longlong *)0x0) {
            LOCK();
            plVar11 = plStack_70 + 1;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            if ((int)*plVar11 == 0) {
              (**(code **)*plStack_70)(plStack_70);
              LOCK();
              piVar1 = (int *)((longlong)plVar13 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plStack_70 + 8))();
              }
            }
          }
          goto code_r0x0001806b7918;
        }
        FUN_1806b7380(param_1,*(undefined8 *)(*plVar13 + 0x18),&uStack_78);
        lVar2 = *(longlong *)(lVar6 + 0x28);
        puVar9 = (undefined8 *)(lVar2 + 8);
        if (lVar2 == 0) {
          puVar9 = puVar12;
        }
        uVar14 = (longlong)plVar13 - (longlong)puVar9 >> 3;
        puVar9 = puVar12;
        if (lVar2 != 0) {
          puVar9 = (undefined8 *)(lVar2 + 8);
        }
        iVar5 = (int)uVar14;
        FUN_1806b9090(lVar6 + 0x18,uVar14 & 0xffffffff,
                      (int)((longlong)plVar13 + (8 - (longlong)puVar9) >> 3) - iVar5);
        puVar9 = (undefined8 *)(*(longlong *)(lVar6 + 0x28) + 8);
        if (*(longlong *)(lVar6 + 0x28) == 0) {
          puVar9 = puVar12;
        }
        plVar13 = puVar9 + iVar5;
        cVar4 = FUN_18057a5b0(2);
        if (cVar4 != '\0') {
          uVar7 = FUN_18057a310();
          uStack_98 = 0x277;
          FUN_18057a4b0(uVar7,2,&UNK_1807edbc8,&UNK_1807edbe8);
        }
        if (0xf < uStack_38) {
          __3_YAXPEAX_Z(CONCAT71(uStack_4f,uStack_50));
        }
        plVar11 = plStack_70;
        uStack_38 = 0xf;
        uStack_40 = 0;
        uStack_50 = 0;
        if (plStack_70 != (longlong *)0x0) {
          LOCK();
          plVar15 = plStack_70 + 1;
          *(int *)plVar15 = (int)*plVar15 + -1;
          UNLOCK();
          if ((int)*plVar15 == 0) {
            (**(code **)*plStack_70)(plStack_70);
            LOCK();
            piVar1 = (int *)((longlong)plVar11 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plStack_70 + 8))();
            }
          }
        }
      }
      else {
        plVar13 = plVar13 + 1;
      }
    }
    cVar4 = FUN_18057a5b0(2);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      uStack_98 = 0x264;
      FUN_18057a4b0(uVar7,2,&UNK_1807ce5a8,&UNK_1807edbe8);
    }
code_r0x0001806b7918:
    if (plStack_60 != (longlong *)0x0) {
      LeaveCriticalSection();
    }
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_b8);
  return;
}

