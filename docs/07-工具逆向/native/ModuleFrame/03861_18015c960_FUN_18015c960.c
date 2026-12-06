
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18015c960(undefined8 param_1)

{
  code *pcVar1;
  char cVar2;
  errno_t eVar3;
  undefined8 uVar4;
  undefined2 *puVar5;
  wchar_t *_Filename;
  undefined8 *puVar6;
  undefined4 *puVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  undefined8 *puVar10;
  longlong lVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined1 auStack_f8 [32];
  uint local_d8;
  undefined4 local_c8 [2];
  undefined8 *local_c0;
  undefined8 *puStack_b8;
  undefined8 *local_b0;
  wchar_t local_a8;
  undefined6 uStack_a6;
  undefined8 local_98;
  ulonglong local_90;
  undefined8 *local_88;
  undefined8 *local_80;
  undefined8 local_78;
  undefined2 local_70;
  undefined6 uStack_6e;
  undefined8 *local_60;
  ulonglong local_58;
  undefined8 local_50 [2];
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_78 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  local_58 = 7;
  puVar12 = (undefined8 *)0x0;
  local_60 = (undefined8 *)0x0;
  local_70 = 0;
  FUN_18003efa0(&local_70,param_1,0,0xffffffffffffffff);
  local_38 = 7;
  local_40 = 0;
  local_50[0]._0_2_ = 0;
  local_c0 = (undefined8 *)0x0;
  puStack_b8 = (undefined8 *)0x0;
  local_b0 = (undefined8 *)0x0;
  if (local_60 != (undefined8 *)0x0) {
    if (local_60 <= (undefined8 *)((longlong)local_60 + -1)) {
      std::_Xout_of_range("invalid string position");
      pcVar1 = (code *)swi(3);
      uVar4 = (*pcVar1)();
      return uVar4;
    }
    puVar5 = &local_70;
    if (7 < local_58) {
      puVar5 = (undefined2 *)CONCAT62(uStack_6e,local_70);
    }
    if (puVar5[(longlong)local_60 + -1] != 0x5c) {
      FUN_18003eb70(&local_70,&DAT_18021da10);
    }
  }
  puVar6 = puVar12;
  puVar10 = puStack_b8;
  puVar13 = local_c0;
  puVar14 = puVar12;
  if (local_60 != (undefined8 *)0x0) {
    do {
      if (local_60 <= puVar14) {
        std::_Xout_of_range("invalid string position");
        pcVar1 = (code *)swi(3);
        uVar4 = (*pcVar1)();
        return uVar4;
      }
      puVar5 = &local_70;
      if (7 < local_58) {
        puVar5 = (undefined2 *)CONCAT62(uStack_6e,local_70);
      }
      if (puVar5[(longlong)puVar14] == 0x5c) {
        if ((local_50 < puVar10) && (puVar13 <= local_50)) {
          uVar9 = (longlong)local_50 - (longlong)puVar13;
          if ((puVar10 == puVar6) && ((longlong)puVar6 - (longlong)puVar10 >> 5 == 0)) {
            lVar11 = (longlong)puVar10 - (longlong)puVar13 >> 5;
            if (lVar11 == 0x7ffffffffffffff) {
              std::_Xlength_error("vector<T> too long");
              pcVar1 = (code *)swi(3);
              uVar4 = (*pcVar1)();
              return uVar4;
            }
            puVar10 = (undefined8 *)(lVar11 + 1);
            uVar8 = (longlong)puVar6 - (longlong)puVar13 >> 5;
            puVar6 = puVar12;
            if (uVar8 <= 0x7ffffffffffffff - (uVar8 >> 1)) {
              puVar6 = (undefined8 *)(uVar8 + (uVar8 >> 1));
            }
            if (puVar6 < puVar10) {
              puVar6 = puVar10;
            }
            FUN_18003e600(&local_c0,puVar6);
            puVar6 = local_b0;
            puVar10 = puStack_b8;
            puVar13 = local_c0;
          }
          local_88 = puVar10;
          local_80 = puVar10;
          if (puVar10 != (undefined8 *)0x0) {
            puVar10[3] = 7;
            puVar10[2] = 0;
            *(undefined2 *)puVar10 = 0;
            FUN_18003efa0(puVar10,(uVar9 & 0xffffffffffffffe0) + (longlong)puVar13,0,
                          0xffffffffffffffff);
          }
        }
        else {
          if ((puVar10 == puVar6) && ((longlong)puVar6 - (longlong)puVar10 >> 5 == 0)) {
            lVar11 = (longlong)puVar10 - (longlong)puVar13 >> 5;
            if (lVar11 == 0x7ffffffffffffff) {
              std::_Xlength_error("vector<T> too long");
              pcVar1 = (code *)swi(3);
              uVar4 = (*pcVar1)();
              return uVar4;
            }
            puVar10 = (undefined8 *)(lVar11 + 1);
            uVar9 = (longlong)puVar6 - (longlong)puVar13 >> 5;
            puVar6 = puVar12;
            if (uVar9 <= 0x7ffffffffffffff - (uVar9 >> 1)) {
              puVar6 = (undefined8 *)(uVar9 + (uVar9 >> 1));
            }
            if (puVar6 < puVar10) {
              puVar6 = puVar10;
            }
            FUN_18003e600(&local_c0,puVar6);
            puVar6 = local_b0;
            puVar10 = puStack_b8;
            puVar13 = local_c0;
          }
          local_88 = puVar10;
          local_80 = puVar10;
          if (puVar10 != (undefined8 *)0x0) {
            puVar10[3] = 7;
            puVar10[2] = 0;
            *(undefined2 *)puVar10 = 0;
            FUN_18003efa0(puVar10,local_50,0,0xffffffffffffffff);
          }
        }
        puVar10 = puVar10 + 4;
        puVar7 = (undefined4 *)&DAT_18021da10;
        puStack_b8 = puVar10;
      }
      else {
        local_c8[0] = 0;
        puVar5 = &local_70;
        if (7 < local_58) {
          puVar5 = (undefined2 *)CONCAT62(uStack_6e,local_70);
        }
        local_d8 = (uint)(ushort)puVar5[(longlong)puVar14];
        _snwprintf_s((wchar_t *)local_c8,2,0xffffffffffffffff,L"%c");
        if ((wchar_t)local_c8[0] != L'\0') {
          lVar11 = -1;
          do {
            lVar11 = lVar11 + 1;
          } while (*(short *)((longlong)local_c8 + lVar11 * 2) != 0);
        }
        puVar7 = local_c8;
      }
      FUN_18003eb70(local_50,puVar7);
      puVar14 = (undefined8 *)((longlong)puVar14 + 1);
    } while (puVar14 < local_60);
  }
  uVar4 = 0;
  puVar12 = puVar13;
  do {
    if (puVar12 == puVar10) {
LAB_18015cd43:
      puVar12 = puVar13;
      if (puVar13 != (undefined8 *)0x0) {
        for (; puVar12 != puVar10; puVar12 = puVar12 + 4) {
          if (7 < (ulonglong)puVar12[3]) {
            operator_delete((void *)*puVar12);
          }
          puVar12[3] = 7;
          puVar12[2] = 0;
          *(undefined2 *)puVar12 = 0;
        }
        operator_delete(puVar13);
      }
      if (7 < local_38) {
        operator_delete((void *)CONCAT62(local_50[0]._2_6_,(undefined2)local_50[0]));
      }
      local_38 = 7;
      local_40 = 0;
      local_50[0]._0_2_ = 0;
      if (7 < local_58) {
        operator_delete((void *)CONCAT62(uStack_6e,local_70));
      }
      return uVar4;
    }
    local_90 = 7;
    local_98 = 0;
    local_a8 = L'\0';
    FUN_18003efa0(&local_a8,puVar12,0,0xffffffffffffffff);
    _Filename = &local_a8;
    if (7 < local_90) {
      _Filename = (wchar_t *)CONCAT62(uStack_a6,local_a8);
    }
    eVar3 = _waccess_s(_Filename,0);
    if (eVar3 == -1) {
      if (7 < local_90) {
        operator_delete((void *)CONCAT62(uStack_a6,local_a8));
      }
      puVar6 = puVar12;
      if (7 < (ulonglong)puVar12[3]) {
        puVar6 = (undefined8 *)*puVar12;
      }
      cVar2 = FUN_18003de00(puVar6);
      if (cVar2 == '\0') {
        uVar4 = 0;
        goto LAB_18015cd43;
      }
      uVar4 = 1;
    }
    else {
      if (7 < local_90) {
        operator_delete((void *)CONCAT62(uStack_a6,local_a8));
      }
      uVar4 = 0;
    }
    puVar12 = puVar12 + 4;
  } while( true );
}

