
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800e3360(longlong *param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  code *pcVar4;
  char cVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  longlong *plVar8;
  undefined8 *puVar9;
  ulonglong uVar10;
  undefined8 *puVar11;
  undefined8 ******ppppppuVar12;
  longlong lVar13;
  longlong lVar14;
  ulonglong uVar15;
  undefined8 *puVar16;
  undefined8 *puVar17;
  undefined1 auStack_98 [32];
  undefined8 *local_78;
  undefined8 *puStack_70;
  undefined8 *local_68;
  undefined8 local_60;
  undefined8 *****local_58 [2];
  undefined4 local_48;
  ulonglong local_40;
  ulonglong local_38;
  
  local_60 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_78 = (undefined8 *)0x0;
  puStack_70 = (undefined8 *)0x0;
  local_68 = (undefined8 *)0x0;
  if (param_1[2] != 0) {
    if (0x3fffffffffffffff < (ulonglong)param_1[2]) {
      std::_Xlength_error("vector<T> too long");
      pcVar4 = (code *)swi(3);
      uVar7 = (*pcVar4)();
      return uVar7;
    }
    FUN_18001f0a0(&local_78);
  }
  puVar2 = (undefined8 *)param_1[1];
  puVar9 = (undefined8 *)*puVar2;
  puVar11 = local_68;
  puVar16 = puStack_70;
  puVar17 = local_78;
  do {
    if (puVar9 == puVar2) {
      plVar3 = (longlong *)param_1[1];
      plVar8 = (longlong *)*plVar3;
      *plVar3 = (longlong)plVar3;
      *(longlong *)(param_1[1] + 8) = param_1[1];
      param_1[2] = 0;
      puVar2 = puVar17;
      if (plVar8 != (longlong *)param_1[1]) {
        do {
          plVar3 = (longlong *)*plVar8;
          operator_delete(plVar8);
          plVar8 = plVar3;
        } while (plVar3 != (longlong *)param_1[1]);
      }
      for (; puVar2 != puVar16; puVar2 = (undefined8 *)((longlong)puVar2 + 4)) {
        if (*param_1 != 0) {
          FUN_1800e3920(local_58,*(undefined4 *)puVar2);
          ppppppuVar12 = local_58;
          if (0xf < local_40) {
            ppppppuVar12 = (undefined8 ******)local_58[0];
          }
          (**(code **)(*(longlong *)*param_1 + 0x18))
                    ((longlong *)*param_1,"ProcessItem",ppppppuVar12,local_48);
          if (0xf < local_40) {
            operator_delete(local_58[0]);
          }
        }
      }
      if (puVar17 != (undefined8 *)0x0) {
        operator_delete(puVar17);
      }
      return 0;
    }
    if ((DAT_1802b4230 & 1) == 0) {
      DAT_1802b4230 = DAT_1802b4230 | 1;
      FUN_18007fb80();
      atexit(thunk_FUN_18007fd40);
    }
    cVar5 = FUN_180080ee0(&DAT_1802b4240,puVar9[2]);
    if (cVar5 == '\0') {
      puVar1 = puVar9 + 3;
      if ((puVar1 < puVar16) && (puVar17 <= puVar1)) {
        lVar13 = (longlong)puVar1 - (longlong)puVar17;
        if ((puVar16 == puVar11) && ((longlong)puVar11 - (longlong)puVar16 >> 2 == 0)) {
          lVar14 = (longlong)puVar16 - (longlong)puVar17 >> 2;
          if (lVar14 == 0x3fffffffffffffff) {
            std::_Xlength_error("vector<T> too long");
            pcVar4 = (code *)swi(3);
            uVar7 = (*pcVar4)();
            return uVar7;
          }
          uVar15 = lVar14 + 1;
          uVar10 = (longlong)puVar11 - (longlong)puVar17 >> 2;
          if (0x3fffffffffffffff - (uVar10 >> 1) < uVar10) {
            uVar10 = 0;
          }
          else {
            uVar10 = uVar10 + (uVar10 >> 1);
          }
          if (uVar10 < uVar15) {
            uVar10 = uVar15;
          }
          FUN_18001f0a0(&local_78,uVar10);
          puVar11 = local_68;
          puVar16 = puStack_70;
          puVar17 = local_78;
        }
        if (puVar16 != (undefined8 *)0x0) {
          uVar6 = *(undefined4 *)((longlong)puVar17 + (lVar13 >> 2) * 4);
LAB_1800e354d:
          *(undefined4 *)puVar16 = uVar6;
        }
      }
      else {
        if ((puVar16 == puVar11) && ((longlong)puVar11 - (longlong)puVar16 >> 2 == 0)) {
          lVar13 = (longlong)puVar16 - (longlong)puVar17 >> 2;
          if (lVar13 == 0x3fffffffffffffff) {
            std::_Xlength_error("vector<T> too long");
            pcVar4 = (code *)swi(3);
            uVar7 = (*pcVar4)();
            return uVar7;
          }
          uVar15 = lVar13 + 1;
          uVar10 = (longlong)puVar11 - (longlong)puVar17 >> 2;
          if (0x3fffffffffffffff - (uVar10 >> 1) < uVar10) {
            uVar10 = 0;
          }
          else {
            uVar10 = uVar10 + (uVar10 >> 1);
          }
          if (uVar10 < uVar15) {
            uVar10 = uVar15;
          }
          FUN_18001f0a0(&local_78,uVar10);
          puVar11 = local_68;
          puVar16 = puStack_70;
          puVar17 = local_78;
        }
        if (puVar16 != (undefined8 *)0x0) {
          uVar6 = *(undefined4 *)puVar1;
          goto LAB_1800e354d;
        }
      }
      puVar16 = (undefined8 *)((longlong)puVar16 + 4);
      puStack_70 = puVar16;
    }
    puVar9 = (undefined8 *)*puVar9;
  } while( true );
}

