
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180046620) */
/* WARNING: Removing unreachable block (ram,0x000180046625) */
/* WARNING: Removing unreachable block (ram,0x00018004662e) */
/* WARNING: Removing unreachable block (ram,0x000180046652) */
/* WARNING: Removing unreachable block (ram,0x000180046660) */
/* WARNING: Removing unreachable block (ram,0x000180046666) */
/* WARNING: Removing unreachable block (ram,0x000180046673) */
/* WARNING: Removing unreachable block (ram,0x000180046638) */
/* WARNING: Removing unreachable block (ram,0x000180046644) */
/* WARNING: Removing unreachable block (ram,0x000180046650) */
/* WARNING: Removing unreachable block (ram,0x000180046676) */

undefined4 FUN_180046350(undefined8 param_1,undefined4 param_2,longlong param_3,int param_4)

{
  int *piVar1;
  char cVar2;
  ulonglong uVar3;
  longlong *plVar4;
  undefined1 *puVar5;
  longlong *plVar6;
  ulonglong uVar7;
  uint uVar8;
  undefined4 uVar9;
  undefined8 *puVar10;
  undefined1 *puVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  longlong lVar14;
  ulonglong _Size;
  ulonglong uVar15;
  char *pcVar16;
  undefined1 auStack_c8 [32];
  longlong local_a8;
  undefined8 *local_98;
  undefined8 local_90;
  longlong local_88;
  longlong local_80;
  longlong *local_78;
  undefined8 *local_70;
  undefined1 *local_68;
  undefined8 local_60;
  undefined1 local_58;
  undefined7 uStack_57;
  ulonglong local_48;
  ulonglong local_40;
  ulonglong local_38;
  
  local_60 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_1801115d0(&DAT_1802b2890,&local_80,param_2);
  if (local_80 == 0) {
    uVar9 = 0xe0000322;
  }
  else {
    local_98 = (undefined8 *)0x0;
    local_90 = 0;
    local_98 = (undefined8 *)FUN_180070560();
    if (0 < param_4) {
      pcVar16 = (char *)(param_3 + 4);
      local_88 = (longlong)param_4;
      do {
        lVar14 = 0;
        local_40 = 0xf;
        local_48 = 0;
        local_58 = 0;
        if (*pcVar16 != '\0') {
          lVar14 = -1;
          do {
            lVar14 = lVar14 + 1;
          } while (pcVar16[lVar14] != '\0');
        }
        FUN_180006300(&local_58,pcVar16,lVar14);
        uVar15 = local_40;
        uVar7 = local_48;
        puVar5 = (undefined1 *)CONCAT71(uStack_57,local_58);
        cVar2 = *(char *)((longlong)local_98[1] + 0x19);
        puVar10 = (undefined8 *)local_98[1];
        puVar13 = local_98;
        while (puVar12 = puVar10, cVar2 == '\0') {
          puVar10 = puVar12 + 4;
          puVar11 = &local_58;
          if (0xf < uVar15) {
            puVar11 = puVar5;
          }
          uVar3 = puVar12[6];
          if (0xf < (ulonglong)puVar12[7]) {
            puVar10 = (undefined8 *)*puVar10;
          }
          _Size = uVar7;
          if (uVar3 < uVar7) {
            _Size = uVar3;
          }
          if (_Size == 0) {
            uVar8 = 0;
          }
          else {
            uVar8 = memcmp(puVar10,puVar11,_Size);
          }
          if (uVar8 == 0) {
            if (uVar3 < uVar7) {
              uVar8 = 0xffffffff;
            }
            else {
              uVar8 = (uint)(uVar3 != uVar7);
            }
          }
          if ((int)uVar8 < 0) {
            puVar10 = (undefined8 *)puVar12[2];
            puVar12 = puVar13;
          }
          else {
            puVar10 = (undefined8 *)*puVar12;
          }
          puVar5 = (undefined1 *)CONCAT71(uStack_57,local_58);
          cVar2 = *(char *)((longlong)puVar10 + 0x19);
          puVar13 = puVar12;
        }
        if (puVar13 == local_98) {
LAB_180046532:
          local_68 = &local_58;
          local_a8 = FUN_180072b50(&local_98);
          FUN_180072bb0(&local_98,&local_70,puVar13,local_a8 + 0x20);
          puVar13 = local_70;
        }
        else {
          puVar10 = puVar13 + 4;
          uVar3 = puVar13[6];
          if (0xf < (ulonglong)puVar13[7]) {
            puVar10 = (undefined8 *)*puVar10;
          }
          puVar11 = &local_58;
          if (0xf < uVar15) {
            puVar11 = puVar5;
          }
          uVar15 = uVar3;
          if (uVar7 < uVar3) {
            uVar15 = uVar7;
          }
          if (uVar15 == 0) {
            uVar8 = 0;
          }
          else {
            uVar8 = memcmp(puVar11,puVar10,uVar15);
          }
          if (uVar8 == 0) {
            if (uVar7 < uVar3) {
              uVar8 = 0xffffffff;
            }
            else {
              uVar8 = (uint)(uVar7 != uVar3);
            }
          }
          if ((int)uVar8 < 0) goto LAB_180046532;
        }
        *(undefined4 *)(puVar13 + 8) = *(undefined4 *)(pcVar16 + -4);
        if (0xf < local_40) {
          operator_delete((void *)CONCAT71(uStack_57,local_58));
        }
        pcVar16 = pcVar16 + 0x84;
        local_88 = local_88 + -1;
      } while (local_88 != 0);
    }
    uVar9 = FUN_1800a2d20(local_80,&local_98);
    cVar2 = *(char *)((longlong)local_98[1] + 0x19);
    plVar6 = (longlong *)local_98[1];
    while (cVar2 == '\0') {
      FUN_180020080(&local_98,plVar6[2]);
      plVar4 = (longlong *)*plVar6;
      if (0xf < (ulonglong)plVar6[7]) {
        operator_delete((void *)plVar6[4]);
      }
      plVar6[7] = 0xf;
      plVar6[6] = 0;
      *(undefined1 *)(plVar6 + 4) = 0;
      operator_delete(plVar6);
      plVar6 = plVar4;
      cVar2 = *(char *)((longlong)plVar4 + 0x19);
    }
    local_98[1] = local_98;
    *local_98 = local_98;
    local_98[2] = local_98;
    local_90 = 0;
    operator_delete(local_98);
  }
  plVar6 = local_78;
  if (local_78 != (longlong *)0x0) {
    LOCK();
    plVar4 = local_78 + 1;
    *(int *)plVar4 = (int)*plVar4 + -1;
    UNLOCK();
    if ((int)*plVar4 == 0) {
      (**(code **)*local_78)(local_78);
      LOCK();
      piVar1 = (int *)((longlong)plVar6 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_78 + 8))();
      }
    }
  }
  return uVar9;
}

