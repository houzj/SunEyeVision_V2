
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180117ad0(longlong param_1,undefined4 param_2)

{
  int *piVar1;
  int *piVar2;
  int iVar3;
  char cVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined8 uVar9;
  longlong lVar10;
  longlong lVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  longlong *plVar14;
  longlong *plVar15;
  undefined8 *puVar16;
  bool bVar17;
  undefined4 local_res10 [2];
  longlong local_res18;
  longlong *local_res20;
  longlong *local_108;
  undefined8 local_100;
  longlong local_f8;
  longlong *local_f0;
  longlong local_e8;
  longlong *local_e0;
  longlong local_d8;
  longlong *local_d0;
  longlong local_c8;
  longlong *local_c0;
  longlong local_b8;
  longlong *local_b0;
  longlong local_a8;
  longlong *local_a0;
  int *local_98;
  undefined8 *local_90;
  longlong *local_88;
  undefined8 local_80;
  longlong local_78;
  longlong *local_70;
  undefined1 local_68 [16];
  undefined1 local_58 [24];
  
  local_80 = 0xfffffffffffffffe;
  local_108 = (longlong *)0x0;
  local_100 = 0;
  local_res10[0] = param_2;
  local_108 = (longlong *)FUN_180079120(&local_108);
  plVar8 = (longlong *)FUN_1800854d0(param_1 + 0xb0,local_res10);
  local_88 = (longlong *)plVar8[1];
  lVar11 = *plVar8;
  if (local_88 != (longlong *)0x0) {
    LOCK();
    *(int *)(local_88 + 1) = (int)local_88[1] + 1;
    UNLOCK();
  }
  plVar8 = (longlong *)(lVar11 + 0x30);
  plVar15 = *(longlong **)*plVar8;
  local_res18 = lVar11;
  local_78 = lVar11;
  local_70 = local_88;
  if (plVar15 != (longlong *)*plVar8) {
    do {
      plVar14 = (longlong *)**(longlong **)(lVar11 + 0x10);
      bVar17 = plVar14 == *(longlong **)(lVar11 + 0x10);
      while (!bVar17) {
        FUN_18010aa90(param_1,&local_c8);
        plVar5 = local_c0;
        if (local_c8 == 0) {
          if (local_c0 != (longlong *)0x0) {
            LOCK();
            plVar7 = local_c0 + 1;
            *(int *)plVar7 = (int)*plVar7 + -1;
            UNLOCK();
            if ((int)*plVar7 == 0) {
              (**(code **)*local_c0)(local_c0);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              *piVar1 = *piVar1 + -1;
              iVar3 = *piVar1;
              UNLOCK();
              plVar5 = local_c0;
joined_r0x000180117c6e:
              lVar11 = local_res18;
              if (iVar3 == 0) {
                (**(code **)(*plVar5 + 8))();
                lVar11 = local_res18;
              }
            }
          }
        }
        else {
          if (local_c0 != (longlong *)0x0) {
            LOCK();
            plVar7 = local_c0 + 1;
            *(int *)plVar7 = (int)*plVar7 + -1;
            UNLOCK();
            if ((int)*plVar7 == 0) {
              (**(code **)*local_c0)(local_c0);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*local_c0 + 8))();
              }
            }
          }
          FUN_18010aa90(param_1,&local_f8);
          plVar5 = local_f0;
          if (local_f8 == 0) {
            if (local_f0 != (longlong *)0x0) {
              LOCK();
              plVar7 = local_f0 + 1;
              *(int *)plVar7 = (int)*plVar7 + -1;
              UNLOCK();
              if ((int)*plVar7 == 0) {
                (**(code **)*local_f0)(local_f0);
                LOCK();
                piVar1 = (int *)((longlong)plVar5 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*local_f0 + 8))();
                }
              }
            }
            FUN_180110c70(param_1,&local_e8);
            plVar5 = local_e0;
            lVar11 = local_res18;
            if (local_e8 != 0) {
              if (local_e0 != (longlong *)0x0) {
                LOCK();
                plVar14 = local_e0 + 1;
                *(int *)plVar14 = (int)*plVar14 + -1;
                UNLOCK();
                if ((int)*plVar14 == 0) {
                  (**(code **)*local_e0)(local_e0);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar5 + 0xc);
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  lVar11 = local_res18;
                  if (*piVar1 == 0) {
                    (**(code **)(*local_e0 + 8))();
                    lVar11 = local_res18;
                  }
                }
              }
              goto LAB_180117d88;
            }
            if (local_e0 != (longlong *)0x0) {
              LOCK();
              plVar7 = local_e0 + 1;
              *(int *)plVar7 = (int)*plVar7 + -1;
              UNLOCK();
              if ((int)*plVar7 == 0) {
                (**(code **)*local_e0)(local_e0);
                LOCK();
                piVar1 = (int *)((longlong)plVar5 + 0xc);
                *piVar1 = *piVar1 + -1;
                iVar3 = *piVar1;
                UNLOCK();
                plVar5 = local_e0;
                goto joined_r0x000180117c6e;
              }
            }
          }
          else {
            if (local_f0 != (longlong *)0x0) {
              LOCK();
              plVar7 = local_f0 + 1;
              *(int *)plVar7 = (int)*plVar7 + -1;
              UNLOCK();
              if ((int)*plVar7 == 0) {
                (**(code **)*local_f0)(local_f0);
                LOCK();
                piVar1 = (int *)((longlong)plVar5 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*local_f0 + 8))();
                }
              }
            }
            uVar9 = FUN_18009e380(param_1 + 0x50,(longlong)plVar15 + 0x1c);
            lVar10 = FUN_18007ca20(uVar9,(longlong)plVar14 + 0x1c);
            lVar11 = local_res18;
            if (lVar10 != 0) goto LAB_180117d88;
          }
        }
        if (*(char *)((longlong)plVar14 + 0x19) == '\0') {
          plVar5 = (longlong *)plVar14[2];
          if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
            cVar4 = *(char *)(*plVar5 + 0x19);
            plVar14 = plVar5;
            plVar5 = (longlong *)*plVar5;
            while (cVar4 == '\0') {
              cVar4 = *(char *)(*plVar5 + 0x19);
              plVar14 = plVar5;
              plVar5 = (longlong *)*plVar5;
            }
          }
          else {
            cVar4 = *(char *)(plVar14[1] + 0x19);
            plVar7 = (longlong *)plVar14[1];
            plVar5 = plVar14;
            while ((plVar14 = plVar7, cVar4 == '\0' && (plVar5 == (longlong *)plVar14[2]))) {
              cVar4 = *(char *)(plVar14[1] + 0x19);
              plVar7 = (longlong *)plVar14[1];
              plVar5 = plVar14;
            }
          }
        }
        bVar17 = plVar14 == *(longlong **)(lVar11 + 0x10);
      }
      FUN_180071bb0(&local_108,local_68,0,(longlong)plVar15 + 0x1c,DAT_1802b2205);
LAB_180117d88:
      if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
        plVar14 = (longlong *)plVar15[2];
        if (*(char *)((longlong)plVar14 + 0x19) == '\0') {
          cVar4 = *(char *)(*plVar14 + 0x19);
          plVar15 = plVar14;
          plVar14 = (longlong *)*plVar14;
          while (cVar4 == '\0') {
            cVar4 = *(char *)(*plVar14 + 0x19);
            plVar15 = plVar14;
            plVar14 = (longlong *)*plVar14;
          }
        }
        else {
          cVar4 = *(char *)(plVar15[1] + 0x19);
          plVar5 = (longlong *)plVar15[1];
          plVar14 = plVar15;
          while ((plVar15 = plVar5, cVar4 == '\0' && (plVar14 == (longlong *)plVar15[2]))) {
            cVar4 = *(char *)(plVar15[1] + 0x19);
            plVar5 = (longlong *)plVar15[1];
            plVar14 = plVar15;
          }
        }
      }
    } while (plVar15 != (longlong *)*plVar8);
  }
  plVar15 = (longlong *)*local_108;
  if (plVar15 != local_108) {
    do {
      FUN_18006ded0(plVar8,(longlong)plVar15 + 0x1c);
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        _DAT_1802b2230 = 1;
        DAT_1802b2238 = 0;
        DAT_1802b2240 = (longlong *)0x0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        _DAT_1802b2270 = 0;
        atexit(thunk_FUN_18001da80);
      }
      plVar14 = DAT_1802b2240;
      lVar11 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar11 == 0) {
        if (plVar14 != (longlong *)0x0) {
          LOCK();
          plVar5 = plVar14 + 1;
          *(int *)plVar5 = (int)*plVar5 + -1;
          UNLOCK();
          if ((int)*plVar5 == 0) {
            (**(code **)*plVar14)(plVar14);
            LOCK();
            piVar1 = (int *)((longlong)plVar14 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar14 + 8))(plVar14);
            }
          }
        }
      }
      else {
        iVar3 = *(int *)(lVar11 + 0x40);
        if (plVar14 != (longlong *)0x0) {
          LOCK();
          plVar5 = plVar14 + 1;
          *(int *)plVar5 = (int)*plVar5 + -1;
          UNLOCK();
          if ((int)*plVar5 == 0) {
            (**(code **)*plVar14)(plVar14);
            LOCK();
            piVar1 = (int *)((longlong)plVar14 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar14 + 8))(plVar14);
            }
          }
        }
        if (iVar3 < 3) {
          if ((DAT_1802b2218 & 1) == 0) {
            DAT_1802b2218 = DAT_1802b2218 | 1;
            _DAT_1802b2230 = 1;
            DAT_1802b2238 = 0;
            DAT_1802b2240 = (longlong *)0x0;
            uRam00000001802b2248 = 0;
            DAT_1802b2250 = 0;
            uRam00000001802b2258 = 0;
            DAT_1802b2260 = 0;
            uRam00000001802b2268 = 0;
            _DAT_1802b2270 = 0;
            atexit(thunk_FUN_18001da80);
          }
          FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Loop[%d] remove verbose outer head node: %d",
                        "CTopoDataMgr::FilterLoopOuterHead",0xbb5,local_res10[0],
                        *(undefined4 *)((longlong)plVar15 + 0x1c));
        }
      }
      if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
        plVar14 = (longlong *)plVar15[2];
        if (*(char *)((longlong)plVar14 + 0x19) == '\0') {
          cVar4 = *(char *)(*plVar14 + 0x19);
          plVar15 = plVar14;
          plVar14 = (longlong *)*plVar14;
          while (cVar4 == '\0') {
            cVar4 = *(char *)(*plVar14 + 0x19);
            plVar15 = plVar14;
            plVar14 = (longlong *)*plVar14;
          }
        }
        else {
          cVar4 = *(char *)(plVar15[1] + 0x19);
          plVar5 = (longlong *)plVar15[1];
          plVar14 = plVar15;
          while ((plVar15 = plVar5, cVar4 == '\0' && (plVar14 == (longlong *)plVar15[2]))) {
            cVar4 = *(char *)(plVar15[1] + 0x19);
            plVar5 = (longlong *)plVar15[1];
            plVar14 = plVar15;
          }
        }
      }
    } while (plVar15 != local_108);
  }
  cVar4 = *(char *)(local_108[1] + 0x19);
  plVar8 = (longlong *)local_108[1];
  while (cVar4 == '\0') {
    FUN_18003c700(&local_108,plVar8[2]);
    plVar15 = (longlong *)*plVar8;
    operator_delete(plVar8);
    plVar8 = plVar15;
    cVar4 = *(char *)((longlong)plVar15 + 0x19);
  }
  local_108[1] = (longlong)local_108;
  *local_108 = (longlong)local_108;
  local_108[2] = (longlong)local_108;
  local_100 = 0;
  local_res20 = (longlong *)(local_res18 + 0x40);
  plVar8 = *(longlong **)*local_res20;
  if (plVar8 != (longlong *)*local_res20) {
    do {
      plVar15 = (longlong *)**(longlong **)(local_res18 + 0x20);
      if (plVar15 != *(longlong **)(local_res18 + 0x20)) {
        do {
          piVar1 = (int *)((longlong)plVar15 + 0x1c);
          FUN_18010aa90(param_1,&local_d8,*piVar1);
          plVar14 = local_d0;
          if (local_d8 == 0) {
            if (local_d0 != (longlong *)0x0) {
              LOCK();
              plVar5 = local_d0 + 1;
              *(int *)plVar5 = (int)*plVar5 + -1;
              UNLOCK();
              if ((int)*plVar5 == 0) {
                (**(code **)*local_d0)(local_d0);
                LOCK();
                piVar2 = (int *)((longlong)plVar14 + 0xc);
                *piVar2 = *piVar2 + -1;
                iVar3 = *piVar2;
                UNLOCK();
                plVar14 = local_d0;
joined_r0x00018011810e:
                if (iVar3 == 0) {
                  (**(code **)(*plVar14 + 8))();
                }
              }
            }
LAB_18011811a:
            FUN_180110c70(param_1,&local_a8,*piVar1);
            plVar14 = local_a0;
            if (local_a8 != 0) {
              if (local_a0 != (longlong *)0x0) {
                LOCK();
                plVar15 = local_a0 + 1;
                *(int *)plVar15 = (int)*plVar15 + -1;
                UNLOCK();
                if ((int)*plVar15 == 0) {
                  (**(code **)*local_a0)(local_a0);
                  LOCK();
                  piVar1 = (int *)((longlong)plVar14 + 0xc);
                  *piVar1 = *piVar1 + -1;
                  UNLOCK();
                  if (*piVar1 == 0) {
                    (**(code **)(*local_a0 + 8))();
                  }
                }
              }
              goto LAB_1801182c6;
            }
            if (local_a0 != (longlong *)0x0) {
              LOCK();
              plVar5 = local_a0 + 1;
              *(int *)plVar5 = (int)*plVar5 + -1;
              UNLOCK();
              if ((int)*plVar5 == 0) {
                (**(code **)*local_a0)(local_a0);
                LOCK();
                piVar1 = (int *)((longlong)plVar14 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*local_a0 + 8))();
                }
              }
            }
          }
          else {
            if (local_d0 != (longlong *)0x0) {
              LOCK();
              plVar5 = local_d0 + 1;
              *(int *)plVar5 = (int)*plVar5 + -1;
              UNLOCK();
              if ((int)*plVar5 == 0) {
                (**(code **)*local_d0)(local_d0);
                LOCK();
                piVar2 = (int *)((longlong)plVar14 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*local_d0 + 8))();
                }
              }
            }
            FUN_18010aa90(param_1,&local_b8,*(undefined4 *)((longlong)plVar8 + 0x1c));
            plVar14 = local_b0;
            if (local_b8 == 0) {
              if (local_b0 != (longlong *)0x0) {
                LOCK();
                plVar5 = local_b0 + 1;
                *(int *)plVar5 = (int)*plVar5 + -1;
                UNLOCK();
                if ((int)*plVar5 == 0) {
                  (**(code **)*local_b0)(local_b0);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar14 + 0xc);
                  *piVar2 = *piVar2 + -1;
                  iVar3 = *piVar2;
                  UNLOCK();
                  plVar14 = local_b0;
                  goto joined_r0x00018011810e;
                }
              }
              goto LAB_18011811a;
            }
            if (local_b0 != (longlong *)0x0) {
              LOCK();
              plVar5 = local_b0 + 1;
              *(int *)plVar5 = (int)*plVar5 + -1;
              UNLOCK();
              if ((int)*plVar5 == 0) {
                (**(code **)*local_b0)(local_b0);
                LOCK();
                piVar2 = (int *)((longlong)plVar14 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*local_b0 + 8))();
                }
              }
            }
            puVar6 = *(undefined8 **)(param_1 + 0x50);
            puVar16 = puVar6;
            if (*(char *)((longlong)puVar6[1] + 0x19) == '\0') {
              puVar12 = (undefined8 *)puVar6[1];
              do {
                if (*(int *)(puVar12 + 4) < *piVar1) {
                  puVar13 = (undefined8 *)puVar12[2];
                }
                else {
                  puVar13 = (undefined8 *)*puVar12;
                  puVar16 = puVar12;
                }
                puVar12 = puVar13;
              } while (*(char *)((longlong)puVar13 + 0x19) == '\0');
            }
            if ((puVar16 == puVar6) || (*piVar1 < *(int *)(puVar16 + 4))) {
              local_98 = piVar1;
              lVar11 = FUN_18009f6e0(param_1 + 0x50);
              FUN_18009f760(param_1 + 0x50,&local_90,puVar16,lVar11 + 0x20,lVar11);
              puVar16 = local_90;
            }
            lVar11 = FUN_18007ca20(puVar16 + 5,(longlong)plVar8 + 0x1c);
            if (lVar11 != 0) goto LAB_1801182c6;
          }
          if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
            plVar14 = (longlong *)plVar15[2];
            if (*(char *)((longlong)plVar14 + 0x19) == '\0') {
              cVar4 = *(char *)(*plVar14 + 0x19);
              plVar15 = plVar14;
              plVar14 = (longlong *)*plVar14;
              while (cVar4 == '\0') {
                cVar4 = *(char *)(*plVar14 + 0x19);
                plVar15 = plVar14;
                plVar14 = (longlong *)*plVar14;
              }
            }
            else {
              cVar4 = *(char *)(plVar15[1] + 0x19);
              plVar5 = (longlong *)plVar15[1];
              plVar14 = plVar15;
              while ((plVar15 = plVar5, cVar4 == '\0' && (plVar14 == (longlong *)plVar15[2]))) {
                cVar4 = *(char *)(plVar15[1] + 0x19);
                plVar5 = (longlong *)plVar15[1];
                plVar14 = plVar15;
              }
            }
          }
        } while (plVar15 != *(longlong **)(local_res18 + 0x20));
      }
      FUN_180071bb0(&local_108,local_58,0,(longlong)plVar8 + 0x1c,DAT_1802b2205);
LAB_1801182c6:
      if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
        plVar15 = (longlong *)plVar8[2];
        if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
          cVar4 = *(char *)(*plVar15 + 0x19);
          plVar8 = plVar15;
          plVar15 = (longlong *)*plVar15;
          while (cVar4 == '\0') {
            cVar4 = *(char *)(*plVar15 + 0x19);
            plVar8 = plVar15;
            plVar15 = (longlong *)*plVar15;
          }
        }
        else {
          cVar4 = *(char *)(plVar8[1] + 0x19);
          plVar14 = (longlong *)plVar8[1];
          plVar15 = plVar8;
          while ((plVar8 = plVar14, cVar4 == '\0' && (plVar15 == (longlong *)plVar8[2]))) {
            cVar4 = *(char *)(plVar8[1] + 0x19);
            plVar14 = (longlong *)plVar8[1];
            plVar15 = plVar8;
          }
        }
      }
    } while (plVar8 != (longlong *)*local_res20);
  }
  plVar8 = (longlong *)*local_108;
  if (plVar8 != local_108) {
    do {
      FUN_18006ded0(local_res20,(longlong)plVar8 + 0x1c);
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        _DAT_1802b2230 = 1;
        DAT_1802b2238 = 0;
        DAT_1802b2240 = (longlong *)0x0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        _DAT_1802b2270 = 0;
        atexit(thunk_FUN_18001da80);
      }
      plVar15 = DAT_1802b2240;
      lVar11 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar11 == 0) {
        if (plVar15 != (longlong *)0x0) {
          LOCK();
          plVar14 = plVar15 + 1;
          *(int *)plVar14 = (int)*plVar14 + -1;
          UNLOCK();
          if ((int)*plVar14 == 0) {
            (**(code **)*plVar15)(plVar15);
            LOCK();
            piVar1 = (int *)((longlong)plVar15 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar15 + 8))(plVar15);
            }
          }
        }
      }
      else {
        iVar3 = *(int *)(lVar11 + 0x40);
        if (plVar15 != (longlong *)0x0) {
          LOCK();
          plVar14 = plVar15 + 1;
          *(int *)plVar14 = (int)*plVar14 + -1;
          UNLOCK();
          if ((int)*plVar14 == 0) {
            (**(code **)*plVar15)(plVar15);
            LOCK();
            piVar1 = (int *)((longlong)plVar15 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar15 + 8))(plVar15);
            }
          }
        }
        if (iVar3 < 3) {
          if ((DAT_1802b2218 & 1) == 0) {
            DAT_1802b2218 = DAT_1802b2218 | 1;
            _DAT_1802b2230 = 1;
            DAT_1802b2238 = 0;
            DAT_1802b2240 = (longlong *)0x0;
            uRam00000001802b2248 = 0;
            DAT_1802b2250 = 0;
            uRam00000001802b2258 = 0;
            DAT_1802b2260 = 0;
            uRam00000001802b2268 = 0;
            _DAT_1802b2270 = 0;
            atexit(thunk_FUN_18001da80);
          }
          FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Loop[%d] remove verbose outer tail node: %d",
                        "CTopoDataMgr::FilterLoopOuterHead",0xbdd,local_res10[0],
                        *(undefined4 *)((longlong)plVar8 + 0x1c));
        }
      }
      if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
        plVar15 = (longlong *)plVar8[2];
        if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
          cVar4 = *(char *)(*plVar15 + 0x19);
          plVar8 = plVar15;
          plVar15 = (longlong *)*plVar15;
          while (cVar4 == '\0') {
            cVar4 = *(char *)(*plVar15 + 0x19);
            plVar8 = plVar15;
            plVar15 = (longlong *)*plVar15;
          }
        }
        else {
          cVar4 = *(char *)(plVar8[1] + 0x19);
          plVar14 = (longlong *)plVar8[1];
          plVar15 = plVar8;
          while ((plVar8 = plVar14, cVar4 == '\0' && (plVar15 == (longlong *)plVar8[2]))) {
            cVar4 = *(char *)(plVar8[1] + 0x19);
            plVar14 = (longlong *)plVar8[1];
            plVar15 = plVar8;
          }
        }
      }
    } while (plVar8 != local_108);
  }
  plVar8 = local_88;
  if (local_88 != (longlong *)0x0) {
    LOCK();
    plVar15 = local_88 + 1;
    *(int *)plVar15 = (int)*plVar15 + -1;
    UNLOCK();
    if ((int)*plVar15 == 0) {
      (**(code **)*local_88)(local_88);
      LOCK();
      piVar1 = (int *)((longlong)plVar8 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar8 + 8))(plVar8);
      }
    }
  }
  cVar4 = *(char *)(local_108[1] + 0x19);
  plVar8 = (longlong *)local_108[1];
  while (cVar4 == '\0') {
    FUN_18003c700(&local_108,plVar8[2]);
    plVar15 = (longlong *)*plVar8;
    operator_delete(plVar8);
    plVar8 = plVar15;
    cVar4 = *(char *)((longlong)plVar15 + 0x19);
  }
  local_108[1] = (longlong)local_108;
  *local_108 = (longlong)local_108;
  local_108[2] = (longlong)local_108;
  local_100 = 0;
  operator_delete(local_108);
  return;
}

