
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_180045f80(undefined8 param_1,undefined4 param_2,longlong param_3,int param_4,
                      longlong param_5,int param_6)

{
  int *piVar1;
  int iVar2;
  longlong *plVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  longlong lVar9;
  char *pcVar10;
  longlong lVar11;
  longlong lVar12;
  longlong lVar13;
  undefined1 auStack_e8 [32];
  int local_c8;
  longlong local_c0;
  longlong *local_b8;
  longlong *local_b0;
  longlong local_a8;
  undefined8 *local_a0;
  longlong local_98;
  longlong local_90;
  undefined8 local_88;
  undefined4 local_80;
  undefined4 local_7c;
  undefined1 local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  undefined4 local_58;
  undefined4 local_54;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_88 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  local_90 = param_5;
  local_c8 = param_4;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_1801115d0(&DAT_1802b2890,&local_c0,param_2);
  if (local_c0 == 0) {
    lVar11 = 0xe0000322;
  }
  else {
    lVar11 = 0;
    local_98 = 0;
    puVar7 = (undefined8 *)FUN_180070420();
    local_a8 = 0;
    local_a0 = puVar7;
    plVar8 = (longlong *)FUN_180070420();
    local_b0 = plVar8;
    if (0 < local_c8) {
      pcVar10 = (char *)(param_3 + 4);
      lVar12 = lVar11;
      lVar13 = lVar11;
      do {
        local_80 = *(undefined4 *)(pcVar10 + -4);
        local_7c = 1;
        local_60 = 0xf;
        local_68 = 0;
        local_78 = 0;
        lVar9 = lVar11;
        if (*pcVar10 != '\0') {
          lVar9 = -1;
          do {
            lVar9 = lVar9 + 1;
          } while (pcVar10[lVar9] != '\0');
        }
        FUN_180006300(&local_78,pcVar10,lVar9);
        lVar9 = FUN_180072e60();
        if (lVar12 == 0x492492492492491) {
          std::_Xlength_error("list<T> too long");
          break;
        }
        lVar12 = lVar12 + 1;
        puVar7[1] = lVar9;
        **(longlong **)(lVar9 + 8) = lVar9;
        local_98 = lVar12;
        if (0xf < local_60) {
          operator_delete((void *)CONCAT71(uStack_77,local_78));
        }
        lVar13 = lVar13 + 1;
        pcVar10 = pcVar10 + 0x184;
      } while (lVar13 < local_c8);
    }
    if (0 < (longlong)param_6) {
      pcVar10 = (char *)(local_90 + 4);
      lVar12 = lVar11;
      do {
        local_58 = *(undefined4 *)(pcVar10 + -4);
        local_54 = 1;
        local_38 = 0xf;
        local_40 = 0;
        local_50 = 0;
        lVar13 = lVar11;
        if (*pcVar10 != '\0') {
          lVar13 = -1;
          do {
            lVar13 = lVar13 + 1;
          } while (pcVar10[lVar13] != '\0');
        }
        FUN_180006300(&local_50,pcVar10,lVar13);
        lVar13 = FUN_180072e60();
        if (local_a8 == 0x492492492492491) {
          std::_Xlength_error("list<T> too long");
          break;
        }
        local_a8 = local_a8 + 1;
        plVar8[1] = lVar13;
        **(longlong **)(lVar13 + 8) = lVar13;
        if (0xf < local_38) {
          operator_delete((void *)CONCAT71(uStack_4f,local_50));
        }
        lVar12 = lVar12 + 1;
        pcVar10 = pcVar10 + 0x184;
      } while (lVar12 < param_6);
    }
    FUN_1800a2380(local_c0,&local_a0,&local_b0);
    plVar3 = (longlong *)*plVar8;
    *plVar8 = (longlong)plVar8;
    plVar8[1] = (longlong)plVar8;
    while (plVar3 != plVar8) {
      plVar4 = (longlong *)*plVar3;
      if (0xf < (ulonglong)plVar3[6]) {
        operator_delete((void *)plVar3[3]);
      }
      plVar3[6] = 0xf;
      plVar3[5] = 0;
      *(undefined1 *)(plVar3 + 3) = 0;
      operator_delete(plVar3);
      plVar3 = plVar4;
    }
    operator_delete(plVar8);
    puVar5 = (undefined8 *)*puVar7;
    *puVar7 = puVar7;
    puVar7[1] = puVar7;
    while (puVar5 != puVar7) {
      puVar6 = (undefined8 *)*puVar5;
      if (0xf < (ulonglong)puVar5[6]) {
        operator_delete((void *)puVar5[3]);
      }
      puVar5[6] = 0xf;
      puVar5[5] = 0;
      *(undefined1 *)(puVar5 + 3) = 0;
      operator_delete(puVar5);
      puVar5 = puVar6;
    }
    operator_delete(puVar7);
  }
  plVar8 = local_b8;
  if (local_b8 != (longlong *)0x0) {
    LOCK();
    plVar3 = local_b8 + 1;
    lVar12 = *plVar3;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)lVar12 == 1) {
      (**(code **)*local_b8)(local_b8);
      LOCK();
      piVar1 = (int *)((longlong)plVar8 + 0xc);
      iVar2 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar2 == 1) {
        (**(code **)(*local_b8 + 8))();
      }
    }
  }
  return lVar11;
}

