
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069f700(undefined8 param_1,char *param_2,undefined4 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  ulonglong uVar3;
  longlong *plVar4;
  longlong *plVar5;
  ulonglong uVar6;
  char cVar7;
  int iVar8;
  uint uVar9;
  undefined8 uVar10;
  longlong lVar11;
  undefined8 *puVar12;
  undefined1 *puVar13;
  longlong *plVar14;
  longlong *plVar15;
  ulonglong uVar16;
  undefined8 *puVar17;
  undefined8 *puVar18;
  undefined4 uVar19;
  undefined1 auStack_128 [32];
  undefined4 *puStack_108;
  char *pcStack_100;
  undefined4 uStack_f8;
  longlong *plStack_e8;
  undefined8 uStack_e0;
  undefined8 *puStack_d8;
  undefined8 *puStack_d0;
  undefined8 uStack_c8;
  undefined4 *puStack_c0;
  char *pcStack_b8;
  undefined8 uStack_b0;
  undefined1 uStack_a8;
  undefined7 uStack_a7;
  ulonglong uStack_98;
  ulonglong uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_b0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_128;
  puStack_c0 = param_3;
  pcStack_b8 = param_2;
  if (param_2 == (char *)0x0) {
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      uVar10 = FUN_18057a310();
      puStack_108 = (undefined4 *)CONCAT44(puStack_108._4_4_,0x138);
      FUN_18057a4b0(uVar10,4,&UNK_1807ea388,&UNK_1807ea6d0);
    }
  }
  else {
    puStack_d8 = (undefined8 *)0x0;
    puStack_d0 = (undefined8 *)0x0;
    lVar11 = 0;
    uStack_c8 = 0;
    uStack_70 = 0xf;
    uStack_78 = 0;
    uStack_88 = 0;
    if (*param_2 != '\0') {
      lVar11 = -1;
      do {
        lVar11 = lVar11 + 1;
      } while (param_2[lVar11] != '\0');
    }
    FUN_180577de0(&uStack_88,param_2,lVar11);
    FUN_18058cf50(&uStack_88,&UNK_1807cfcb0,&puStack_d8);
    if (0xf < uStack_70) {
      __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
    }
    puVar18 = puStack_d0;
    puVar17 = puStack_d8;
    lVar11 = (longlong)puStack_d0 - (longlong)puStack_d8 >> 5;
    if (lVar11 == 0) {
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar10 = FUN_18057a310();
        puStack_108 = (undefined4 *)CONCAT44(puStack_108._4_4_,0x140);
        FUN_18057a4b0(uVar10,4,&UNK_1807ea800,&UNK_1807ea6d0);
      }
    }
    else if (lVar11 == 1) {
      puVar12 = puStack_d8;
      if (0xf < (ulonglong)puStack_d8[3]) {
        puVar12 = (undefined8 *)*puStack_d8;
      }
      iVar8 = FUN_18069f220(param_1,puVar12,param_3);
code_r0x00018069fa5c:
      if (iVar8 == 0) {
        cVar7 = FUN_18057a5b0(2);
        if (cVar7 != '\0') {
          uVar10 = FUN_18057a310();
          uStack_f8 = *param_3;
          puStack_108 = (undefined4 *)CONCAT44(puStack_108._4_4_,0x16f);
          pcStack_100 = param_2;
          FUN_18057a4b0(uVar10,2,&UNK_1807ea490,&UNK_1807ea6d0);
        }
      }
      else {
        cVar7 = FUN_18057a5b0(4);
        if (cVar7 != '\0') {
          uVar10 = FUN_18057a310();
          puStack_108 = (undefined4 *)CONCAT44(puStack_108._4_4_,0x173);
          pcStack_100 = param_2;
          FUN_18057a4b0(uVar10,4,&UNK_1807ea4c8,&UNK_1807ea6d0);
        }
      }
    }
    else {
      uStack_90 = 0xf;
      uStack_98 = 0;
      uStack_a8 = 0;
      uVar19 = FUN_180577f30(&uStack_a8,puStack_d8,0,0xffffffffffffffff);
      if (uStack_98 == 0) {
        cVar7 = FUN_18057a5b0(4);
        if (cVar7 != '\0') {
          uVar10 = FUN_18057a310();
          puStack_108 = (undefined4 *)CONCAT44(puStack_108._4_4_,0x151);
          FUN_18057a4b0(uVar10,4,&UNK_1807ea7e0,&UNK_1807ea6d0);
        }
      }
      else {
        uStack_e0 = 0;
        plStack_e8 = (longlong *)FUN_18058c5d0(uVar19,0,0);
        uVar10 = FUN_1805d32d0();
        FUN_1805dd720(uVar10,&plStack_e8);
        plVar15 = plStack_e8;
        plVar14 = (longlong *)*plStack_e8;
        if (plVar14 != plStack_e8) {
code_r0x00018069f911:
          puVar12 = (undefined8 *)
                    (**(code **)(*(longlong *)(plVar14[2] + 0x218) + 0x48))
                              ((longlong *)(plVar14[2] + 0x218),auStack_68);
          uVar6 = uStack_98;
          uVar3 = puVar12[2];
          if (0xf < (ulonglong)puVar12[3]) {
            puVar12 = (undefined8 *)*puVar12;
          }
          puVar13 = &uStack_a8;
          if (0xf < uStack_90) {
            puVar13 = (undefined1 *)CONCAT71(uStack_a7,uStack_a8);
          }
          uVar16 = uVar3;
          if (uStack_98 < uVar3) {
            uVar16 = uStack_98;
          }
          if (uVar16 == 0) {
            uVar9 = 0;
          }
          else {
            uVar9 = func_0x00018074660a(puVar13,puVar12);
          }
          if (uVar9 == 0) {
            if (uVar6 < uVar3) {
              uVar9 = 0xffffffff;
            }
            else {
              uVar9 = (uint)(uVar6 != uVar3);
            }
          }
          if (0xf < uStack_50) {
            __3_YAXPEAX_Z(auStack_68[0]);
          }
          if (uVar9 != 0) goto code_r0x00018069f996;
          iVar8 = (**(code **)(*(longlong *)plVar14[2] + 0xf0))();
          if (iVar8 != 0) {
            puStack_108 = puStack_c0;
            iVar8 = FUN_18069ce50(param_1);
            plVar14 = (longlong *)*plVar15;
            *plVar15 = (longlong)plVar15;
            plVar15[1] = (longlong)plVar15;
            if (plVar14 != plVar15) {
              do {
                plVar4 = (longlong *)*plVar14;
                plVar5 = (longlong *)plVar14[3];
                if (plVar5 != (longlong *)0x0) {
                  LOCK();
                  plVar1 = plVar5 + 1;
                  *(int *)plVar1 = (int)*plVar1 + -1;
                  UNLOCK();
                  plVar15 = plStack_e8;
                  if ((int)*plVar1 == 0) {
                    (**(code **)*plVar5)(plVar5);
                    LOCK();
                    piVar2 = (int *)((longlong)plVar5 + 0xc);
                    *piVar2 = *piVar2 + -1;
                    UNLOCK();
                    plVar15 = plStack_e8;
                    if (*piVar2 == 0) {
                      (**(code **)(*plVar5 + 8))(plVar5);
                      plVar15 = plStack_e8;
                    }
                  }
                }
                __3_YAXPEAX_Z(plVar14);
                plVar14 = plVar4;
              } while (plVar4 != plVar15);
            }
            __3_YAXPEAX_Z(plVar15);
            param_2 = pcStack_b8;
            param_3 = puStack_c0;
            puVar17 = puStack_d8;
            puVar18 = puStack_d0;
            if (0xf < uStack_90) {
              __3_YAXPEAX_Z(CONCAT71(uStack_a7,uStack_a8));
              param_2 = pcStack_b8;
              param_3 = puStack_c0;
              puVar17 = puStack_d8;
              puVar18 = puStack_d0;
            }
            goto code_r0x00018069fa5c;
          }
        }
code_r0x00018069faed:
        cVar7 = FUN_18057a5b0(4);
        if (cVar7 != '\0') {
          uVar10 = FUN_18057a310();
          puStack_108 = (undefined4 *)CONCAT44(puStack_108._4_4_,0x164);
          FUN_18057a4b0(uVar10,4,&UNK_1807ea820,&UNK_1807ea6d0);
        }
        plVar14 = (longlong *)*plVar15;
        *plVar15 = (longlong)plVar15;
        plVar15[1] = (longlong)plVar15;
        if (plVar14 != plVar15) {
          do {
            plVar4 = (longlong *)*plVar14;
            plVar5 = (longlong *)plVar14[3];
            if (plVar5 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar5 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              plVar15 = plStack_e8;
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar5)(plVar5);
                LOCK();
                piVar2 = (int *)((longlong)plVar5 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                plVar15 = plStack_e8;
                if (*piVar2 == 0) {
                  (**(code **)(*plVar5 + 8))(plVar5);
                  plVar15 = plStack_e8;
                }
              }
            }
            __3_YAXPEAX_Z(plVar14);
            plVar14 = plVar4;
            puVar17 = puStack_d8;
            puVar18 = puStack_d0;
          } while (plVar4 != plVar15);
        }
        __3_YAXPEAX_Z(plVar15);
      }
      if (0xf < uStack_90) {
        __3_YAXPEAX_Z(CONCAT71(uStack_a7,uStack_a8));
      }
    }
    puVar12 = puVar17;
    if (puVar17 != (undefined8 *)0x0) {
      for (; puVar12 != puVar18; puVar12 = puVar12 + 4) {
        if (0xf < (ulonglong)puVar12[3]) {
          __3_YAXPEAX_Z(*puVar12);
        }
        puVar12[3] = 0xf;
        puVar12[2] = 0;
        *(undefined1 *)puVar12 = 0;
      }
      __3_YAXPEAX_Z(puVar17);
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_128);
  return;
code_r0x00018069f996:
  plVar14 = (longlong *)*plVar14;
  if (plVar14 == plVar15) goto code_r0x00018069faed;
  goto code_r0x00018069f911;
}

