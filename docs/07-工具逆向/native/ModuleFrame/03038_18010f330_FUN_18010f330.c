
/* WARNING: Removing unreachable block (ram,0x00018010f6e1) */
/* WARNING: Removing unreachable block (ram,0x00018010f6e7) */
/* WARNING: Removing unreachable block (ram,0x00018010f6f5) */
/* WARNING: Removing unreachable block (ram,0x00018010f7d1) */
/* WARNING: Removing unreachable block (ram,0x00018010f7d7) */
/* WARNING: Removing unreachable block (ram,0x00018010f7e5) */
/* WARNING: Removing unreachable block (ram,0x00018010f4c1) */
/* WARNING: Removing unreachable block (ram,0x00018010f4c7) */
/* WARNING: Removing unreachable block (ram,0x00018010f4d5) */
/* WARNING: Removing unreachable block (ram,0x00018010f671) */
/* WARNING: Removing unreachable block (ram,0x00018010f677) */
/* WARNING: Removing unreachable block (ram,0x00018010f685) */
/* WARNING: Removing unreachable block (ram,0x00018010f77a) */
/* WARNING: Removing unreachable block (ram,0x00018010f780) */
/* WARNING: Removing unreachable block (ram,0x00018010f78e) */

undefined8 FUN_18010f330(longlong param_1,undefined4 param_2)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 *puVar3;
  longlong lVar4;
  longlong lVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  longlong *plVar11;
  longlong *plVar12;
  undefined4 local_res10 [2];
  longlong *local_res18;
  undefined8 in_stack_fffffffffffffea8;
  undefined4 uVar14;
  longlong **pplVar13;
  longlong *local_148;
  undefined8 local_140;
  longlong *local_138;
  undefined8 local_130;
  undefined8 local_128;
  longlong *local_120;
  longlong *local_118;
  undefined8 local_110;
  longlong *local_108;
  undefined8 local_100;
  longlong local_f8;
  longlong *local_f0;
  longlong local_e8;
  longlong lStack_e0;
  longlong local_d8;
  longlong lStack_d0;
  undefined8 local_c8;
  longlong *plStack_c0;
  longlong local_b8;
  longlong lStack_b0;
  longlong local_a8;
  longlong lStack_a0;
  undefined8 local_98;
  undefined8 uStack_90;
  undefined8 local_88;
  undefined8 uStack_80;
  undefined8 local_78;
  undefined8 uStack_70;
  undefined8 local_68;
  undefined4 *local_60;
  longlong *local_58;
  longlong local_50;
  longlong *local_48;
  
  uVar14 = (undefined4)((ulonglong)in_stack_fffffffffffffea8 >> 0x20);
  local_68 = 0xfffffffffffffffe;
  local_res10[0] = param_2;
  cVar6 = FUN_18001dbc0(1);
  if (cVar6 != '\0') {
    uVar8 = FUN_18001db50();
    FUN_180015b40(uVar8,1,"[%s@%d] Update loop, id=%d","CTopoDataMgr::UpdateLoopRelation",
                  CONCAT44(uVar14,0x447),local_res10[0]);
  }
  FUN_180117ad0(param_1,local_res10[0]);
  puVar9 = (undefined8 *)FUN_1800854d0(param_1 + 0xb0,local_res10);
  local_res18 = (longlong *)puVar9[1];
  puVar3 = (undefined4 *)*puVar9;
  if (local_res18 != (longlong *)0x0) {
    LOCK();
    *(int *)(local_res18 + 1) = (int)local_res18[1] + 1;
    UNLOCK();
  }
  local_60 = puVar3;
  local_58 = local_res18;
  FUN_180112e00(param_1,&local_108,puVar3 + 4);
  FUN_180112e00(param_1,&local_118,puVar3 + 8);
  FUN_180112e00(param_1,&local_148,puVar3 + 0xc);
  FUN_180112e00(param_1,&local_138,puVar3 + 0x10);
  plVar10 = (longlong *)FUN_1800854d0(param_1 + 0xa0,local_res10);
  plVar12 = (longlong *)plVar10[1];
  lVar4 = *plVar10;
  if (plVar12 != (longlong *)0x0) {
    LOCK();
    *(int *)(plVar12 + 1) = (int)plVar12[1] + 1;
    UNLOCK();
  }
  pplVar13 = &local_138;
  local_50 = lVar4;
  local_48 = plVar12;
  FUN_1800ad430(lVar4,&local_108,&local_118,&local_148,pplVar13);
  *(undefined4 *)(lVar4 + 0x128) = *puVar3;
  plVar10 = (longlong *)*local_148;
  if (plVar10 != local_148) {
    do {
      if (*(int *)(lVar4 + 0x128) == 0) {
        lStack_b0 = plVar10[3];
        local_b8 = plVar10[2];
        if (lStack_b0 != 0) {
          LOCK();
          *(int *)(lStack_b0 + 8) = *(int *)(lStack_b0 + 8) + 1;
          UNLOCK();
        }
        iVar7 = FUN_180115d90(param_1,&local_b8);
        if (iVar7 == 0) {
          local_78 = 0;
          uStack_70 = 0;
          if (plVar12 != (longlong *)0x0) {
            LOCK();
            *(int *)(plVar12 + 1) = (int)plVar12[1] + 1;
            UNLOCK();
          }
          FUN_180015c40(&local_78,lVar4,plVar12);
          puVar9 = &local_78;
LAB_18010f617:
          FUN_18001dfd0(plVar10[2],puVar9);
        }
        else {
          FUN_180110c70(param_1,&local_f8,iVar7);
          lVar5 = local_f8;
          if (local_f8 == 0) {
            cVar6 = FUN_18001dbc0(4);
            uVar14 = (undefined4)((ulonglong)pplVar13 >> 0x20);
            if (cVar6 != '\0') {
              uVar8 = FUN_18001db50();
              pplVar13 = (longlong **)CONCAT44(uVar14,0x46a);
              FUN_180015b40(uVar8,4,"[%s@%d] GetLoop[%d] fail","CTopoDataMgr::UpdateLoopRelation",
                            pplVar13,iVar7);
            }
          }
          else {
            local_98 = 0;
            uStack_90 = 0;
            if (plVar12 != (longlong *)0x0) {
              LOCK();
              *(int *)(plVar12 + 1) = (int)plVar12[1] + 1;
              UNLOCK();
            }
            FUN_180015c40(&local_98,lVar4,plVar12);
            FUN_18001dfd0(lVar5,&local_98);
          }
          plVar11 = local_f0;
          if (local_f0 != (longlong *)0x0) {
            LOCK();
            plVar1 = local_f0 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*local_f0)(local_f0);
              LOCK();
              piVar2 = (int *)((longlong)plVar11 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*local_f0 + 8))();
              }
            }
          }
        }
      }
      else if (*(int *)(plVar10[2] + 0x30) == 3) {
        local_88 = 0;
        uStack_80 = 0;
        if (plVar12 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar12 + 1) = (int)plVar12[1] + 1;
          UNLOCK();
        }
        FUN_180015c40(&local_88,lVar4,plVar12);
        puVar9 = &local_88;
        goto LAB_18010f617;
      }
      plVar10 = (longlong *)*plVar10;
    } while (plVar10 != local_148);
  }
  plVar10 = (longlong *)*local_138;
  if (plVar10 != local_138) {
    do {
      if (*(int *)(lVar4 + 0x128) == 0) {
        lStack_e0 = plVar10[3];
        local_e8 = plVar10[2];
        if (lStack_e0 != 0) {
          LOCK();
          *(int *)(lStack_e0 + 8) = *(int *)(lStack_e0 + 8) + 1;
          UNLOCK();
        }
        iVar7 = FUN_180115d90(param_1,&local_e8);
        if (iVar7 == 0) {
          lStack_a0 = plVar10[3];
          local_a8 = plVar10[2];
          if (lStack_a0 != 0) {
            LOCK();
            *(int *)(lStack_a0 + 8) = *(int *)(lStack_a0 + 8) + 1;
            UNLOCK();
          }
          plVar11 = &local_a8;
LAB_18010f7fa:
          FUN_18001dfd0(lVar4,plVar11);
        }
        else {
          FUN_180110c70(param_1,&local_128,iVar7);
          plVar11 = local_120;
          if (local_120 != (longlong *)0x0) {
            LOCK();
            *(int *)(local_120 + 1) = (int)local_120[1] + 1;
            UNLOCK();
          }
          plStack_c0 = local_120;
          local_c8 = local_128;
          FUN_18001dfd0(lVar4,&local_c8);
          plVar1 = local_120;
          if (plVar11 != (longlong *)0x0) {
            LOCK();
            plVar11 = plVar11 + 1;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            if ((int)*plVar11 == 0) {
              (**(code **)*local_120)(local_120);
              LOCK();
              piVar2 = (int *)((longlong)plVar1 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*local_120 + 8))();
              }
            }
          }
        }
      }
      else {
        lVar5 = plVar10[2];
        if (*(int *)(lVar5 + 0x30) == 3) {
          lStack_d0 = plVar10[3];
          if (lStack_d0 != 0) {
            LOCK();
            *(int *)(lStack_d0 + 8) = *(int *)(lStack_d0 + 8) + 1;
            UNLOCK();
          }
          plVar11 = &local_d8;
          local_d8 = lVar5;
          goto LAB_18010f7fa;
        }
      }
      plVar10 = (longlong *)*plVar10;
    } while (plVar10 != local_138);
  }
  if (plVar12 != (longlong *)0x0) {
    LOCK();
    plVar10 = plVar12 + 1;
    *(int *)plVar10 = (int)*plVar10 + -1;
    UNLOCK();
    if ((int)*plVar10 == 0) {
      (**(code **)*plVar12)(plVar12);
      LOCK();
      piVar2 = (int *)((longlong)plVar12 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar12 + 8))(plVar12);
      }
    }
  }
  plVar12 = (longlong *)*local_138;
  *local_138 = (longlong)local_138;
  local_138[1] = (longlong)local_138;
  local_130 = 0;
  if (plVar12 != local_138) {
    do {
      plVar10 = (longlong *)*plVar12;
      plVar11 = (longlong *)plVar12[3];
      if (plVar11 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar11 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar11)(plVar11);
          LOCK();
          piVar2 = (int *)((longlong)plVar11 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar11 + 8))(plVar11);
          }
        }
      }
      operator_delete(plVar12);
      plVar12 = plVar10;
    } while (plVar10 != local_138);
  }
  operator_delete(local_138);
  plVar12 = (longlong *)*local_148;
  *local_148 = (longlong)local_148;
  local_148[1] = (longlong)local_148;
  local_140 = 0;
  if (plVar12 != local_148) {
    do {
      plVar10 = (longlong *)*plVar12;
      plVar11 = (longlong *)plVar12[3];
      if (plVar11 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar11 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar11)(plVar11);
          LOCK();
          piVar2 = (int *)((longlong)plVar11 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar11 + 8))(plVar11);
          }
        }
      }
      operator_delete(plVar12);
      plVar12 = plVar10;
    } while (plVar10 != local_148);
  }
  operator_delete(local_148);
  plVar12 = (longlong *)*local_118;
  *local_118 = (longlong)local_118;
  local_118[1] = (longlong)local_118;
  local_110 = 0;
  if (plVar12 != local_118) {
    do {
      plVar10 = (longlong *)*plVar12;
      plVar11 = (longlong *)plVar12[3];
      if (plVar11 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar11 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar11)(plVar11);
          LOCK();
          piVar2 = (int *)((longlong)plVar11 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar11 + 8))(plVar11);
          }
        }
      }
      operator_delete(plVar12);
      plVar12 = plVar10;
    } while (plVar10 != local_118);
  }
  operator_delete(local_118);
  plVar12 = (longlong *)*local_108;
  *local_108 = (longlong)local_108;
  local_108[1] = (longlong)local_108;
  local_100 = 0;
  if (plVar12 != local_108) {
    do {
      plVar10 = (longlong *)*plVar12;
      plVar11 = (longlong *)plVar12[3];
      if (plVar11 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar11 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar11)(plVar11);
          LOCK();
          piVar2 = (int *)((longlong)plVar11 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar11 + 8))(plVar11);
          }
        }
      }
      operator_delete(plVar12);
      plVar12 = plVar10;
    } while (plVar10 != local_108);
  }
  operator_delete(local_108);
  plVar12 = local_res18;
  if (local_res18 != (longlong *)0x0) {
    LOCK();
    plVar10 = local_res18 + 1;
    *(int *)plVar10 = (int)*plVar10 + -1;
    UNLOCK();
    if ((int)*plVar10 == 0) {
      (**(code **)*local_res18)(local_res18);
      LOCK();
      piVar2 = (int *)((longlong)plVar12 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar12 + 8))(plVar12);
      }
    }
  }
  return 0;
}

