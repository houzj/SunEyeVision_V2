
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800deb10(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  undefined4 uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  ulonglong uVar11;
  char cVar12;
  uint uVar13;
  longlong lVar14;
  undefined8 **ppuVar15;
  undefined8 uVar16;
  undefined8 *puVar17;
  undefined1 *puVar18;
  undefined8 *puVar19;
  ulonglong uVar20;
  int iVar21;
  undefined1 auStack_e8 [32];
  undefined4 local_c8;
  undefined4 local_c0;
  int local_b8;
  longlong *local_b0;
  longlong *local_a8;
  undefined4 local_a0 [2];
  longlong local_98;
  undefined8 *local_90;
  undefined8 *local_88;
  undefined4 local_80;
  longlong local_78;
  longlong *local_70;
  undefined8 *local_68;
  undefined8 *local_60;
  undefined8 local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  ulonglong local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  local_80 = 0;
  puVar5 = *(undefined8 **)(param_1 + 0x118);
  puVar6 = (undefined8 *)*puVar5;
  local_98 = param_1;
  do {
    if (puVar6 == puVar5) {
      return 0;
    }
    if (puVar6[2] != 0) {
      local_b8 = 0;
      local_38 = 0xf;
      local_40 = 0;
      local_50 = 0;
      FUN_180006300(&local_50,"ModuStatus",10);
      uVar4 = *(undefined4 *)(puVar6[2] + 0x2c);
      lVar14 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0x198));
      local_a0[0] = uVar4;
      FUN_18009ac40(lVar14 + 8,&local_68,local_a0);
      if (local_68 == *(undefined8 **)(lVar14 + 8)) {
        iVar21 = -0x1ffffcec;
      }
      else {
        FUN_1800cb190(lVar14,&local_b0,uVar4);
        uVar11 = local_40;
        plVar10 = local_a8;
        if (local_b0 == (longlong *)0x0) {
          if (local_a8 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_a8 + 1;
            lVar14 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar14 == 1) {
              (**(code **)*local_a8)(local_a8);
              LOCK();
              piVar2 = (int *)((longlong)plVar10 + 0xc);
              iVar21 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar21 == 1) {
                (**(code **)(*local_a8 + 8))();
              }
            }
          }
          iVar21 = -0x1ffffffd;
        }
        else {
          puVar7 = (undefined8 *)*local_b0;
          cVar12 = *(char *)((longlong)puVar7[1] + 0x19);
          puVar9 = puVar7;
          puVar19 = (undefined8 *)puVar7[1];
          plVar10 = local_b0;
          while (local_b0 = plVar10, cVar12 == '\0') {
            puVar17 = puVar19 + 4;
            puVar18 = &local_50;
            if (0xf < local_38) {
              puVar18 = (undefined1 *)CONCAT71(uStack_4f,local_50);
            }
            uVar8 = puVar19[6];
            if (0xf < (ulonglong)puVar19[7]) {
              puVar17 = (undefined8 *)*puVar17;
            }
            uVar20 = uVar11;
            if (uVar8 < uVar11) {
              uVar20 = uVar8;
            }
            if (uVar20 == 0) {
              uVar13 = 0;
            }
            else {
              uVar13 = memcmp(puVar17,puVar18,uVar20);
            }
            if (uVar13 == 0) {
              if (uVar8 < uVar11) {
                uVar13 = 0xffffffff;
              }
              else {
                uVar13 = (uint)(uVar8 != uVar11);
              }
            }
            if ((int)uVar13 < 0) {
              puVar17 = (undefined8 *)puVar19[2];
              puVar19 = puVar9;
            }
            else {
              puVar17 = (undefined8 *)*puVar19;
            }
            puVar9 = puVar19;
            puVar19 = puVar17;
            plVar10 = local_b0;
            cVar12 = *(char *)((longlong)puVar17 + 0x19);
          }
          if (puVar9 == puVar7) {
LAB_1800ded30:
            local_88 = puVar7;
            ppuVar15 = &local_88;
          }
          else {
            puVar19 = puVar9 + 4;
            uVar8 = puVar9[6];
            if (0xf < (ulonglong)puVar9[7]) {
              puVar19 = (undefined8 *)*puVar19;
            }
            puVar18 = &local_50;
            if (0xf < local_38) {
              puVar18 = (undefined1 *)CONCAT71(uStack_4f,local_50);
            }
            uVar20 = uVar8;
            if (uVar11 < uVar8) {
              uVar20 = uVar11;
            }
            if (uVar20 == 0) {
              uVar13 = 0;
            }
            else {
              uVar13 = memcmp(puVar18,puVar19,uVar20);
            }
            if (uVar13 == 0) {
              if (uVar11 < uVar8) {
                uVar13 = 0xffffffff;
              }
              else {
                uVar13 = (uint)(uVar11 != uVar8);
              }
            }
            if ((int)uVar13 < 0) goto LAB_1800ded30;
            local_90 = puVar9;
            ppuVar15 = &local_90;
          }
          local_60 = *ppuVar15;
          if (local_60 == puVar7) {
            iVar21 = -0x1ffffcec;
          }
          else {
            FUN_1800f7840(plVar10,&local_78,&local_50);
            plVar10 = local_70;
            if (local_78 == 0) {
              if (local_70 != (longlong *)0x0) {
                LOCK();
                plVar1 = local_70 + 1;
                lVar14 = *plVar1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)lVar14 == 1) {
                  (**(code **)*local_70)(local_70);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar10 + 0xc);
                  iVar21 = *piVar2;
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (iVar21 == 1) {
                    (**(code **)(*plVar10 + 8))(plVar10);
                  }
                }
              }
              iVar21 = -0x1ffffffd;
            }
            else {
              lVar14 = *(longlong *)(local_78 + 0x10);
              iVar21 = -0x1ffffcec;
              if (lVar14 != 0) {
                if (*(int *)(lVar14 + 0x68) < 1) {
                  iVar21 = -0x1fffffec;
                  if (*(int *)(lVar14 + 0x68) == 0) {
                    iVar21 = -0x1ffffcec;
                  }
                }
                else {
                  local_b8 = *(int *)(*(longlong *)(lVar14 + 0x70) + 8);
                  iVar21 = 0;
                }
              }
              if (local_70 != (longlong *)0x0) {
                LOCK();
                plVar1 = local_70 + 1;
                lVar14 = *plVar1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)lVar14 == 1) {
                  (**(code **)*local_70)(local_70);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar10 + 0xc);
                  iVar3 = *piVar2;
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (iVar3 == 1) {
                    (**(code **)(*plVar10 + 8))(plVar10);
                  }
                }
              }
              plVar10 = local_a8;
              if (iVar21 == 0) {
                if (local_a8 != (longlong *)0x0) {
                  LOCK();
                  plVar1 = local_a8 + 1;
                  lVar14 = *plVar1;
                  *(int *)plVar1 = (int)*plVar1 + -1;
                  UNLOCK();
                  if ((int)lVar14 == 1) {
                    (**(code **)*local_a8)(local_a8);
                    LOCK();
                    piVar2 = (int *)((longlong)plVar10 + 0xc);
                    iVar21 = *piVar2;
                    *piVar2 = *piVar2 + -1;
                    UNLOCK();
                    if (iVar21 == 1) {
                      (**(code **)(*local_a8 + 8))();
                    }
                  }
                }
                iVar21 = 0;
                goto LAB_1800dee8a;
              }
            }
          }
          plVar10 = local_a8;
          if (local_a8 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_a8 + 1;
            lVar14 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)lVar14 == 1) {
              (**(code **)*local_a8)(local_a8);
              LOCK();
              piVar2 = (int *)((longlong)plVar10 + 0xc);
              iVar3 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (iVar3 == 1) {
                (**(code **)(*local_a8 + 8))();
              }
            }
          }
        }
      }
LAB_1800dee8a:
      if (0xf < local_38) {
        operator_delete((void *)CONCAT71(uStack_4f,local_50));
      }
      param_1 = local_98;
      if ((iVar21 == 0) && (local_b8 != 1)) {
        cVar12 = FUN_18001dbc0(2);
        if (cVar12 != '\0') {
          uVar4 = *(undefined4 *)(puVar6[2] + 0x2c);
          uVar16 = FUN_18001db50();
          local_c8 = 0x2f7;
          local_c0 = uVar4;
          FUN_180015b40(uVar16,2,"[%s@%d] module [%d] is in NG state","CProcedure::IsNG");
        }
        return 1;
      }
    }
    puVar6 = (undefined8 *)*puVar6;
  } while( true );
}

