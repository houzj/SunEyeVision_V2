
/* WARNING: Removing unreachable block (ram,0x00018006dbb4) */
/* WARNING: Removing unreachable block (ram,0x00018006dbc0) */
/* WARNING: Removing unreachable block (ram,0x00018006dbc9) */
/* WARNING: Removing unreachable block (ram,0x00018006dbee) */
/* WARNING: Removing unreachable block (ram,0x00018006dbf8) */
/* WARNING: Removing unreachable block (ram,0x00018006dbfe) */
/* WARNING: Removing unreachable block (ram,0x00018006dc0b) */
/* WARNING: Removing unreachable block (ram,0x00018006dbd3) */
/* WARNING: Removing unreachable block (ram,0x00018006dbe0) */
/* WARNING: Removing unreachable block (ram,0x00018006dbec) */
/* WARNING: Removing unreachable block (ram,0x00018006dc0e) */
/* WARNING: Removing unreachable block (ram,0x00018006dca4) */
/* WARNING: Removing unreachable block (ram,0x00018006dcb0) */
/* WARNING: Removing unreachable block (ram,0x00018006dcb9) */
/* WARNING: Removing unreachable block (ram,0x00018006dcde) */
/* WARNING: Removing unreachable block (ram,0x00018006dce8) */
/* WARNING: Removing unreachable block (ram,0x00018006dcee) */
/* WARNING: Removing unreachable block (ram,0x00018006dcfb) */
/* WARNING: Removing unreachable block (ram,0x00018006dcc3) */
/* WARNING: Removing unreachable block (ram,0x00018006dcd0) */
/* WARNING: Removing unreachable block (ram,0x00018006dcdc) */
/* WARNING: Removing unreachable block (ram,0x00018006dcfe) */

void FUN_18006d870(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 **ppuVar10;
  undefined8 uVar11;
  undefined8 *puVar12;
  longlong *plVar13;
  int local_res18 [2];
  int local_res20 [2];
  undefined8 *local_108;
  undefined8 local_100;
  longlong *local_f8;
  longlong local_f0;
  undefined8 *local_e8;
  undefined8 local_e0;
  undefined8 *local_d8;
  undefined8 local_d0;
  undefined4 local_c8 [2];
  longlong *local_c0;
  undefined8 local_b8;
  undefined8 *local_b0;
  undefined8 *local_a8;
  undefined8 local_a0;
  undefined1 local_98 [8];
  longlong local_90;
  longlong *local_88;
  undefined1 local_78 [16];
  undefined1 local_68 [16];
  undefined1 local_58 [16];
  undefined1 local_48 [16];
  
  local_a0 = 0xfffffffffffffffe;
  local_b8 = 0;
  local_c0 = (longlong *)FUN_18001f150(param_1,0,0);
  local_e8 = (undefined8 *)0x0;
  local_e0 = 0;
  local_e8 = (undefined8 *)FUN_180079120(&local_e8);
  local_d8 = (undefined8 *)0x0;
  local_d0 = 0;
  local_d8 = (undefined8 *)FUN_180079120(&local_d8);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  iVar7 = FUN_180115740(&DAT_1802b2890,&local_c0);
  if (iVar7 == 0) {
    plVar13 = (longlong *)*local_c0;
    if (plVar13 != local_c0) {
      do {
        plVar3 = (longlong *)plVar13[3];
        lVar4 = plVar13[2];
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          *(int *)(plVar3 + 1) = (int)plVar3[1] + 1;
          UNLOCK();
        }
        local_90 = lVar4;
        local_88 = plVar3;
        if ((((lVar4 != 0) && (iVar7 = *(int *)(lVar4 + 0x50), iVar7 != 10999)) && (iVar7 != 100000)
            ) && (local_res20[0] = iVar7,
                 FUN_180071bb0(&local_e8,local_68,0,local_res20,DAT_1802b2205),
                 *(char *)(lVar4 + 0xe8) != '\0')) {
          local_f8 = (longlong *)0x0;
          local_f0 = 0;
          local_f8 = (longlong *)FUN_180079120(&local_f8);
          local_c8[0] = *(undefined4 *)(lVar4 + 0x50);
          FUN_180071bb0(&local_f8,local_58,0,local_c8,DAT_1802b2205);
          while (local_f0 != 0) {
            iVar7 = *(int *)(*local_f8 + 0x1c);
            local_108 = (undefined8 *)0x0;
            local_100 = 0;
            local_res18[0] = iVar7;
            local_108 = (undefined8 *)FUN_180079120(&local_108);
            if ((DAT_1802b4120 & 1) == 0) {
              DAT_1802b4120 = DAT_1802b4120 | 1;
              FUN_1800e39c0();
              atexit(thunk_FUN_1800e3ac0);
            }
            cVar6 = *(char *)((longlong)local_108[1] + 0x19);
            plVar1 = (longlong *)local_108[1];
            while (cVar6 == '\0') {
              FUN_18003c700(&local_108,plVar1[2]);
              plVar5 = (longlong *)*plVar1;
              operator_delete(plVar1);
              plVar1 = plVar5;
              cVar6 = *(char *)((longlong)plVar5 + 0x19);
            }
            local_108[1] = local_108;
            *local_108 = local_108;
            local_108[2] = local_108;
            local_100 = 0;
            puVar8 = (undefined8 *)DAT_1802b4130[1];
            puVar12 = DAT_1802b4130;
            if (*(char *)((longlong)DAT_1802b4130[1] + 0x19) == '\0') {
              do {
                if (*(int *)(puVar8 + 4) < iVar7) {
                  puVar9 = (undefined8 *)puVar8[2];
                }
                else {
                  puVar9 = (undefined8 *)*puVar8;
                  puVar12 = puVar8;
                }
                puVar8 = puVar9;
              } while (*(char *)((longlong)puVar9 + 0x19) == '\0');
              if ((puVar12 == DAT_1802b4130) || (iVar7 < *(int *)(puVar12 + 4))) goto LAB_18006dad4;
              local_b0 = puVar12;
              ppuVar10 = &local_b0;
            }
            else {
LAB_18006dad4:
              local_a8 = DAT_1802b4130;
              ppuVar10 = &local_a8;
            }
            if ((*ppuVar10 != DAT_1802b4130) &&
               (ppuVar10 = (undefined8 **)(*ppuVar10 + 5), &local_108 != ppuVar10)) {
              FUN_180070280(&local_108);
              FUN_180077c20(&local_108,ppuVar10,0);
            }
            FUN_180071840(&local_f8,*local_108);
            FUN_18006ded0(&local_f8,local_res18);
            FUN_180071bb0(&local_d8,local_48,0,local_res18,DAT_1802b2205);
            cVar6 = *(char *)((longlong)local_108[1] + 0x19);
            plVar1 = (longlong *)local_108[1];
            while (cVar6 == '\0') {
              FUN_18003c700(&local_108,plVar1[2]);
              plVar5 = (longlong *)*plVar1;
              operator_delete(plVar1);
              plVar1 = plVar5;
              cVar6 = *(char *)((longlong)plVar5 + 0x19);
            }
            local_108[1] = local_108;
            *local_108 = local_108;
            local_108[2] = local_108;
            local_100 = 0;
            operator_delete(local_108);
          }
          local_f0 = 0;
          cVar6 = *(char *)(local_f8[1] + 0x19);
          plVar1 = (longlong *)local_f8[1];
          while (cVar6 == '\0') {
            FUN_18003c700(&local_f8,plVar1[2]);
            plVar5 = (longlong *)*plVar1;
            operator_delete(plVar1);
            plVar1 = plVar5;
            cVar6 = *(char *)((longlong)plVar5 + 0x19);
          }
          local_f8[1] = (longlong)local_f8;
          *local_f8 = (longlong)local_f8;
          local_f8[2] = (longlong)local_f8;
          local_f0 = 0;
          operator_delete(local_f8);
        }
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar3 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar3 + 8))(plVar3);
            }
          }
        }
        plVar13 = (longlong *)*plVar13;
      } while (plVar13 != local_c0);
    }
    LOCK();
    *(int *)(param_1 + 0x3f8) = (int)local_e0 - (int)local_d0;
    UNLOCK();
    cVar6 = FUN_18001dbc0(1);
    if (cVar6 != '\0') {
      uVar11 = FUN_18001db50();
      FUN_180015b40(uVar11,1,"[%s@%d] %d procedure can run","CControlDelegate::ResetProcedureCount",
                    0x2048,*(undefined4 *)(param_1 + 0x3f8));
    }
  }
  FUN_18006f0c0(&local_d8,local_98,*local_d8,local_d8);
  operator_delete(local_d8);
  FUN_18006f0c0(&local_e8,local_78,*local_e8,local_e8);
  operator_delete(local_e8);
  FUN_18001ee90(&local_c0);
  operator_delete(local_c0);
  return;
}

