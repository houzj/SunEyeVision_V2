
ulonglong FUN_180023a60(undefined8 *param_1,longlong param_2,ulonglong param_3,int param_4,
                       uint param_5)

{
  undefined1 *puVar1;
  code *pcVar2;
  void *pvVar3;
  int *piVar4;
  ulonglong *puVar5;
  ulonglong uVar6;
  undefined1 *puVar7;
  ulonglong *puVar8;
  int *piVar9;
  longlong lVar10;
  ulonglong uVar11;
  ulonglong uVar12;
  longlong lVar13;
  int iVar14;
  void *pvVar15;
  int local_res20;
  ulonglong *local_98;
  ulonglong *local_90;
  ulonglong *local_88;
  ulonglong local_80;
  ulonglong local_78;
  ulonglong local_70;
  ulonglong *local_68;
  ulonglong local_60;
  void *local_58;
  void *pvStack_50;
  undefined8 local_48;
  void *local_40;
  undefined8 uStack_38;
  undefined8 local_30;
  undefined8 local_28;
  
  local_28 = 0xfffffffffffffffe;
  local_res20 = param_4;
  if ((char)param_5 != '\0') {
    if ((param_3 == 0) && (param_4 == -2)) {
      return 0xfffffffffffffffe;
    }
    puVar8 = (ulonglong *)0x0;
    local_98 = (ulonglong *)0x0;
    local_88 = (ulonglong *)0x0;
    local_80 = (ulonglong)param_4;
    local_68 = (ulonglong *)0x0;
    puVar5 = puVar8;
    local_60 = local_80;
    if (local_80 != 0xfffffffffffffffe) {
      do {
        uVar12 = 0;
        local_90 = local_68;
        local_60 = local_80;
        if ((&local_60 < local_68) && (puVar5 <= &local_60)) {
          local_78 = (longlong)&local_60 - (longlong)puVar5 >> 3;
          if ((local_68 == puVar8) && ((longlong)puVar8 - (longlong)local_68 >> 3 == 0)) {
            lVar10 = (longlong)local_68 - (longlong)puVar5 >> 3;
            if (lVar10 == 0x1fffffffffffffff) {
              std::_Xlength_error("vector<T> too long");
              pcVar2 = (code *)swi(3);
              uVar12 = (*pcVar2)();
              return uVar12;
            }
            uVar11 = lVar10 + 1;
            uVar6 = (longlong)puVar8 - (longlong)puVar5 >> 3;
            if (uVar6 <= 0x1fffffffffffffff - (uVar6 >> 1)) {
              uVar12 = uVar6 + (uVar6 >> 1);
            }
            if (uVar12 < uVar11) {
              uVar12 = uVar11;
            }
            FUN_1800365c0(&local_98,uVar12);
            puVar8 = local_88;
            puVar5 = local_98;
            local_68 = local_90;
          }
          if (local_68 != (ulonglong *)0x0) {
            *local_68 = puVar5[local_78];
          }
        }
        else {
          if ((local_68 == puVar8) && ((longlong)puVar8 - (longlong)local_68 >> 3 == 0)) {
            lVar10 = (longlong)local_68 - (longlong)puVar5 >> 3;
            if (lVar10 == 0x1fffffffffffffff) {
              std::_Xlength_error("vector<T> too long");
              pcVar2 = (code *)swi(3);
              uVar12 = (*pcVar2)();
              return uVar12;
            }
            uVar11 = lVar10 + 1;
            uVar6 = (longlong)puVar8 - (longlong)puVar5 >> 3;
            if (uVar6 <= 0x1fffffffffffffff - (uVar6 >> 1)) {
              uVar12 = uVar6 + (uVar6 >> 1);
            }
            if (uVar12 < uVar11) {
              uVar12 = uVar11;
            }
            FUN_1800365c0(&local_98,uVar12);
            puVar8 = local_88;
            puVar5 = local_98;
            local_68 = local_90;
          }
          if (local_68 != (ulonglong *)0x0) {
            *local_68 = local_80;
          }
        }
        local_68 = local_68 + 1;
        local_80 = (ulonglong)*(int *)(param_1[0x6f] + local_80 * 4);
      } while (local_80 != 0xfffffffffffffffe);
      local_60 = 0xfffffffffffffffe;
    }
    puVar8 = local_68;
    local_80 = (longlong)local_68 - (longlong)puVar5 >> 3;
    local_78 = param_3 % (ulonglong)param_1[0x6d];
    local_70 = (ulonglong)(local_78 != 0) + param_3 / (ulonglong)param_1[0x6d];
    iVar14 = (int)local_80 - (int)local_70;
    local_90 = local_68;
    if (0 < iVar14) {
      if (local_70 == 0) {
        local_res20 = -2;
      }
      else {
        *(undefined4 *)(param_1[0x6f] + -4 + puVar5[local_70] * 4) = 0xfffffffe;
      }
      FUN_180032180(&local_40,(longlong)iVar14);
      puVar5 = puVar5 + local_70;
      memmove(local_40,puVar5,((longlong)puVar8 - (longlong)puVar5 >> 3) * 8);
      if (puVar5 == local_98) {
        local_68 = local_98;
        local_90 = local_98;
        puVar8 = local_98;
      }
      else if (puVar5 != puVar8) {
        memmove(puVar5,puVar8,0);
        puVar8 = puVar5;
        local_90 = puVar5;
        local_68 = puVar5;
      }
      puVar5 = local_98;
      FUN_180024c40(param_1,&local_40,1);
      if (local_40 != (void *)0x0) {
        operator_delete(local_40);
      }
    }
    uVar12 = 0;
    local_70 = param_3 / (ulonglong)param_1[0x6d];
    local_60 = 0;
    uVar6 = local_60;
    if (local_80 != 0) {
      for (; (uVar6 = uVar12, local_70 != 0 && (puVar8 = local_68, uVar12 < local_80));
          uVar12 = uVar12 + 1) {
        FUN_180021560(param_1 + 3,puVar5[uVar12] + 1,param_1[0x6d] * uVar12 + param_2);
        local_70 = local_70 - 1;
        puVar8 = local_68;
      }
    }
    local_60 = uVar6;
    if (puVar5 == puVar8) {
LAB_180023df1:
      local_68 = (ulonglong *)0x0;
    }
    else if (local_60 == 0) {
      local_68 = (ulonglong *)*puVar5;
    }
    else {
      if (local_res20 == -2) goto LAB_180023df1;
      local_68 = (ulonglong *)puVar5[local_60 - 1];
    }
    uVar12 = local_60;
    if (local_70 != 0) {
      do {
        piVar4 = (int *)param_1[0x6f];
        for (piVar9 = piVar4; (piVar9 != (int *)param_1[0x70] && (*piVar9 != -1));
            piVar9 = piVar9 + 1) {
        }
        uVar6 = (longlong)piVar9 - (longlong)piVar4 >> 2;
        if (uVar6 == (longlong)(param_1[0x70] - param_1[0x6f]) >> 2) {
          FUN_180024960(param_1,1);
          piVar4 = (int *)param_1[0x6f];
          for (piVar9 = piVar4; (piVar9 != (int *)param_1[0x70] && (*piVar9 != -1));
              piVar9 = piVar9 + 1) {
          }
          uVar6 = (longlong)piVar9 - (longlong)piVar4 >> 2;
        }
        piVar4[uVar6] = -2;
        iVar14 = (int)uVar6;
        if (local_res20 != -2) {
          *(int *)(param_1[0x6f] + (longlong)local_68 * 4) = (int)uVar6;
          iVar14 = local_res20;
        }
        local_res20 = iVar14;
        FUN_180021560(param_1 + 3,uVar6 + 1,param_1[0x6d] * uVar12 + param_2);
        uVar12 = uVar12 + 1;
        local_70 = local_70 - 1;
        local_68 = (ulonglong *)uVar6;
      } while (local_70 != 0);
      local_70 = 0;
      puVar5 = local_98;
    }
    if (local_78 != 0) {
      if (uVar12 < local_80) {
        uVar6 = puVar5[uVar12];
        iVar14 = local_res20;
      }
      else {
        piVar4 = (int *)param_1[0x6f];
        for (piVar9 = piVar4; (piVar9 != (int *)param_1[0x70] && (*piVar9 != -1));
            piVar9 = piVar9 + 1) {
        }
        uVar6 = (longlong)piVar9 - (longlong)piVar4 >> 2;
        if (uVar6 == (longlong)(param_1[0x70] - param_1[0x6f]) >> 2) {
          FUN_180024960(param_1,1);
          piVar4 = (int *)param_1[0x6f];
          for (piVar9 = piVar4; (piVar9 != (int *)param_1[0x70] && (*piVar9 != -1));
              piVar9 = piVar9 + 1) {
          }
          uVar6 = (longlong)piVar9 - (longlong)piVar4 >> 2;
        }
        piVar4[uVar6] = -2;
        iVar14 = (int)uVar6;
        if (local_res20 != -2) {
          *(int *)(param_1[0x6f] + (longlong)local_68 * 4) = (int)uVar6;
          iVar14 = local_res20;
        }
      }
      local_res20 = iVar14;
      param_5 = param_5 & 0xffffff00;
      local_40 = (void *)0x0;
      uStack_38 = 0;
      local_30 = 0;
      FUN_180034900(&local_40,param_1[0x6d],&param_5);
      pvVar3 = local_40;
      pvVar15 = (void *)(param_1[0x6d] * uVar12 + param_2);
      memmove(local_40,pvVar15,(local_78 + param_1[0x6d] * uVar12 + param_2) - (longlong)pvVar15);
      FUN_180021560(param_1 + 3,uVar6 + 1,pvVar3);
      if (pvVar3 != (void *)0x0) {
        operator_delete(pvVar3);
      }
    }
    uVar12 = (ulonglong)local_res20;
    if (local_98 == (ulonglong *)0x0) {
      return uVar12;
    }
    goto LAB_180024695;
  }
  if (param_3 == 0) {
    if (param_4 == -2) {
      return 0xfffffffffffffffe;
    }
  }
  else if (*(int *)(*(longlong *)param_1[0x77] + 0x74) == -2) {
    lVar10 = FUN_180024850(param_1,1);
    puVar1 = (undefined1 *)*param_1;
    lVar13 = param_1[1] - (longlong)puVar1;
    if ((undefined1 *)param_1[1] < puVar1) {
      lVar13 = 0;
    }
    if (lVar13 != 0) {
      puVar7 = puVar1;
      do {
        *puVar7 = 0;
        puVar7 = puVar7 + 1;
      } while ((longlong)puVar7 - (longlong)puVar1 != lVar13);
    }
    local_78 = lVar10;
    FUN_180021880(param_1 + 3,lVar10,*param_1);
    local_40 = (void *)0x0;
    uStack_38 = 0;
    local_30 = 0;
    FUN_180035430(&local_40);
    FUN_180022da0(param_1,&local_40);
    *(int *)(*(longlong *)param_1[0x77] + 0x74) = (int)lVar10;
    *(undefined4 *)(*(longlong *)param_1[0x77] + 0x78) = *(undefined4 *)(param_1 + 0x6d);
  }
  puVar5 = (ulonglong *)0x0;
  local_98 = (ulonglong *)0x0;
  local_88 = (ulonglong *)0x0;
  local_90 = (ulonglong *)0x0;
  puVar8 = puVar5;
  while (local_70 = (ulonglong)param_4, local_80 = local_70, local_70 != 0xfffffffffffffffe) {
    uVar12 = 0;
    if ((&local_80 < local_90) && (puVar5 <= &local_80)) {
      local_78 = (longlong)&local_80 - (longlong)puVar5 >> 3;
      if ((local_90 == puVar8) && ((longlong)puVar8 - (longlong)local_90 >> 3 == 0)) {
        lVar10 = (longlong)local_90 - (longlong)puVar5 >> 3;
        if (lVar10 == 0x1fffffffffffffff) {
          std::_Xlength_error("vector<T> too long");
          pcVar2 = (code *)swi(3);
          uVar12 = (*pcVar2)();
          return uVar12;
        }
        uVar11 = lVar10 + 1;
        uVar6 = (longlong)puVar8 - (longlong)puVar5 >> 3;
        if (uVar6 <= 0x1fffffffffffffff - (uVar6 >> 1)) {
          uVar12 = uVar6 + (uVar6 >> 1);
        }
        if (uVar12 < uVar11) {
          uVar12 = uVar11;
        }
        FUN_1800365c0(&local_98,uVar12);
        puVar5 = local_98;
        puVar8 = local_88;
      }
      if (local_90 != (ulonglong *)0x0) {
        *local_90 = puVar5[local_78];
        puVar5 = local_98;
        puVar8 = local_88;
      }
    }
    else {
      if ((local_90 == puVar8) && ((longlong)puVar8 - (longlong)local_90 >> 3 == 0)) {
        lVar10 = (longlong)local_90 - (longlong)puVar5 >> 3;
        if (lVar10 == 0x1fffffffffffffff) {
          std::_Xlength_error("vector<T> too long");
          pcVar2 = (code *)swi(3);
          uVar12 = (*pcVar2)();
          return uVar12;
        }
        uVar11 = lVar10 + 1;
        uVar6 = (longlong)puVar8 - (longlong)puVar5 >> 3;
        if (uVar6 <= 0x1fffffffffffffff - (uVar6 >> 1)) {
          uVar12 = uVar6 + (uVar6 >> 1);
        }
        if (uVar12 < uVar11) {
          uVar12 = uVar11;
        }
        FUN_1800365c0(&local_98,uVar12);
        puVar5 = local_98;
        puVar8 = local_88;
      }
      if (local_90 != (ulonglong *)0x0) {
        *local_90 = local_70;
        puVar5 = local_98;
        puVar8 = local_88;
      }
    }
    local_90 = local_90 + 1;
    param_4 = *(int *)(param_1[0x72] + local_70 * 4);
  }
  lVar10 = (longlong)local_90 - (longlong)puVar5 >> 3;
  local_70 = param_3 % (ulonglong)param_1[0x6e];
  lVar13 = (ulonglong)(local_70 != 0) + param_3 / (ulonglong)param_1[0x6e];
  local_58 = (void *)0x0;
  pvStack_50 = (void *)0x0;
  local_48 = 0;
  param_5 = (int)lVar10 - (int)lVar13;
  if ((int)param_5 < 1) {
    if ((int)param_5 < 0) {
      uVar12 = param_1[0x6d];
      FUN_180031010(&local_58,
                    ((ulonglong)(longlong)*(int *)(*(longlong *)param_1[0x77] + 0x78) / uVar12 +
                    (ulonglong)
                    ((ulonglong)(longlong)*(int *)(*(longlong *)param_1[0x77] + 0x78) % uVar12 != 0)
                    ) * uVar12);
      FUN_180023830(param_1,(longlong)*(int *)(*(longlong *)param_1[0x77] + 0x74),local_58);
      FUN_180031010(&local_58,(longlong)*(int *)(*(longlong *)param_1[0x77] + 0x78));
      local_80 = (ulonglong)(int)-param_5;
      iVar14 = 0;
      if (-param_5 != 0) {
        param_5 = param_5 & 0xffffff00;
        lVar10 = lVar10 + -1;
        local_78 = local_80;
        do {
          piVar4 = (int *)param_1[0x72];
          for (piVar9 = piVar4; (piVar9 != (int *)param_1[0x73] && (*piVar9 != -1));
              piVar9 = piVar9 + 1) {
          }
          lVar13 = (longlong)piVar9 - (longlong)piVar4 >> 2;
          if (lVar13 == (longlong)(param_1[0x73] - param_1[0x72]) >> 2) {
            FUN_180024960(param_1,0);
            piVar4 = (int *)param_1[0x72];
            for (piVar9 = piVar4; (piVar9 != (int *)param_1[0x73] && (*piVar9 != -1));
                piVar9 = piVar9 + 1) {
            }
            lVar13 = (longlong)piVar9 - (longlong)piVar4 >> 2;
          }
          piVar4[lVar13] = -2;
          iVar14 = (int)lVar13;
          if (local_res20 != -2) {
            *(int *)(param_1[0x72] + lVar10 * 4) = (int)lVar13;
            iVar14 = local_res20;
          }
          local_res20 = iVar14;
          FUN_180034a80(&local_58,&local_60,(longlong)local_58 + lVar13,param_1[0x6e],&param_5);
          local_78 = local_78 - 1;
          lVar10 = lVar13;
        } while (local_78 != 0);
        iVar14 = (int)local_80;
        local_78 = 0;
      }
      *(int *)(*(longlong *)param_1[0x77] + 0x78) = iVar14 * *(int *)(param_1 + 0x6e);
      goto LAB_18002450c;
    }
LAB_180024519:
    uVar12 = param_1[0x6d];
    FUN_180031010(&local_58,
                  ((ulonglong)(longlong)*(int *)(*(longlong *)param_1[0x77] + 0x78) / uVar12 +
                  (ulonglong)
                  ((ulonglong)(longlong)*(int *)(*(longlong *)param_1[0x77] + 0x78) % uVar12 != 0))
                  * uVar12);
    FUN_180023830(param_1,(longlong)*(int *)(*(longlong *)param_1[0x77] + 0x74),local_58);
    FUN_180031010(&local_58,(longlong)*(int *)(*(longlong *)param_1[0x77] + 0x78));
  }
  else {
    if (lVar13 == 0) {
      local_res20 = -2;
    }
    else {
      *(undefined4 *)(param_1[0x72] + -4 + puVar5[lVar13] * 4) = 0xfffffffe;
    }
    FUN_180032180(&local_40,(longlong)(int)param_5);
    memmove(local_40,local_98 + lVar13,((longlong)local_90 - (longlong)(local_98 + lVar13) >> 3) * 8
           );
    puVar5 = local_98 + lVar13;
    if (puVar5 == local_98) {
      std::_Container_base0::_Orphan_all((_Container_base0 *)&local_98);
      local_90 = local_98;
    }
    else if (puVar5 != local_90) {
      memmove(puVar5,local_90,0);
      local_90 = puVar5;
    }
    FUN_180024c40(param_1,&local_40,0);
    if (local_40 != (void *)0x0) {
      std::_Container_base0::_Orphan_all((_Container_base0 *)&local_40);
      operator_delete(local_40);
    }
LAB_18002450c:
    if (local_58 == pvStack_50) goto LAB_180024519;
  }
  uVar12 = (ulonglong)local_res20;
  local_78 = uVar12;
  FUN_1800246c0(param_1,uVar12,&local_98,0);
  param_3 = param_3 / (ulonglong)param_1[0x6e];
  uVar6 = 0;
  if (param_3 != 0) {
    do {
      lVar10 = param_1[0x6e];
      uVar11 = uVar6 + 1;
      pvVar15 = (void *)(lVar10 * uVar6 + param_2);
      memmove((void *)((longlong)local_58 + lVar10 * local_98[uVar6]),pvVar15,
              (uVar11 * lVar10 + param_2) - (longlong)pvVar15);
      uVar12 = local_78;
      uVar6 = uVar11;
    } while (uVar11 < param_3);
  }
  if (local_70 != 0) {
    lVar10 = param_1[0x6e] * param_3;
    pvVar15 = (void *)(lVar10 + param_2);
    memmove((void *)(local_98[param_3] * param_1[0x6e] + (longlong)local_58),pvVar15,
            (local_70 + lVar10 + param_2) - (longlong)pvVar15);
  }
  FUN_180023a60(param_1,local_58,(longlong)*(int *)(*(longlong *)param_1[0x77] + 0x78),
                *(undefined4 *)(*(longlong *)param_1[0x77] + 0x74),1);
  if (local_58 != (void *)0x0) {
    std::_Container_base0::_Orphan_all((_Container_base0 *)&local_58);
    operator_delete(local_58);
    local_58 = (void *)0x0;
    pvStack_50 = (void *)0x0;
    local_48 = 0;
  }
  if (local_98 == (ulonglong *)0x0) {
    return uVar12;
  }
  std::_Container_base0::_Orphan_all((_Container_base0 *)&local_98);
LAB_180024695:
  operator_delete(local_98);
  return uVar12;
}

