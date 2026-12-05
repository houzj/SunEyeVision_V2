
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8
FUN_1800e7130(undefined8 param_1,undefined8 param_2,undefined8 *param_3,undefined4 *param_4)

{
  longlong *plVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  longlong *plVar6;
  char *pcVar7;
  longlong *plVar8;
  undefined8 *puVar9;
  char *pcVar10;
  char *pcVar11;
  undefined4 uVar12;
  undefined1 auStack_3d8 [32];
  undefined4 local_3b8;
  undefined1 *local_3b0;
  undefined8 local_3a8;
  undefined **local_398 [2];
  longlong local_388;
  uint local_380;
  void *local_378;
  undefined8 *local_360;
  longlong local_350;
  longlong local_348;
  int local_32c;
  uint local_320 [2];
  void *local_318;
  void *pvStack_310;
  undefined1 *local_2f0;
  undefined1 local_2e8 [88];
  undefined **local_290;
  undefined1 *local_288;
  undefined1 local_280 [84];
  int local_22c;
  undefined8 local_228;
  undefined8 local_220;
  undefined8 local_218;
  undefined **local_210;
  undefined1 *local_208;
  undefined1 local_200 [84];
  int local_1ac;
  undefined8 local_1a8;
  undefined8 local_1a0;
  undefined8 local_198;
  undefined **local_190;
  undefined1 *local_188;
  undefined1 local_180 [84];
  int local_12c;
  undefined8 local_128;
  undefined8 local_120;
  undefined8 local_118;
  undefined **local_110;
  undefined1 *local_108;
  undefined1 local_100 [84];
  int local_ac;
  undefined8 local_a8;
  undefined8 local_a0;
  undefined8 local_98;
  undefined1 local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_3a8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_3d8;
  pcVar11 = (char *)0x0;
  FUN_1801043c0(local_398);
  FUN_1801047e0(local_398,param_2);
  puVar9 = local_360;
  if (local_32c != 0) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      if (local_318 == pvStack_310) {
        local_3b0 = &DAT_18021cf35;
      }
      else {
        local_3b0 = (undefined1 *)FUN_1801022b0(local_320);
      }
      uVar4 = FUN_18001db50();
      local_3b8 = 0x104;
      FUN_180015b40(uVar4,4,"[%s@%d] Open xml failed, error=%s",
                    "CQueryConfigParam::QueryModuleConfigParam_V310");
    }
    FUN_180104570(local_398);
    return 0xe0000204;
  }
  for (; puVar9 != (undefined8 *)0x0; puVar9 = (undefined8 *)puVar9[10]) {
    lVar5 = (**(code **)*puVar9)(puVar9);
    if (lVar5 != 0) {
      puVar9 = *(undefined8 **)(lVar5 + 0x38);
      goto joined_r0x0001800e723d;
    }
  }
  cVar2 = FUN_18001dbc0(4);
  if (cVar2 != '\0') {
    uVar4 = FUN_18001db50();
    local_3b8 = 0x10c;
    FUN_180015b40(uVar4,4,"[%s@%d] Root element is null",
                  "CQueryConfigParam::QueryModuleConfigParam_V310");
  }
  goto LAB_1800e7b2e;
joined_r0x0001800e723d:
  if (puVar9 == (undefined8 *)0x0) goto LAB_1800e7290;
  plVar6 = (longlong *)(**(code **)*puVar9)(puVar9);
  if (plVar6 != (longlong *)0x0) {
    lVar5 = (**(code **)(*plVar6 + 0x30))(plVar6);
    pcVar7 = pcVar11;
    if (lVar5 == 0) {
      pcVar7 = (char *)FUN_1801022b0(plVar6 + 3);
    }
    if ((pcVar7 == "Category") || (iVar3 = strncmp(pcVar7,"Category",0x7fffffff), iVar3 == 0))
    goto joined_r0x0001800e7296;
  }
  puVar9 = (undefined8 *)puVar9[10];
  goto joined_r0x0001800e723d;
joined_r0x0001800e74a4:
  if (puVar9 == (undefined8 *)0x0) goto LAB_1800e7b2e;
  plVar8 = (longlong *)(**(code **)*puVar9)(puVar9);
  if (plVar8 != (longlong *)0x0) {
    lVar5 = (**(code **)(*plVar8 + 0x30))(plVar8);
    pcVar7 = pcVar11;
    if (lVar5 == 0) {
      pcVar7 = (char *)FUN_1801022b0(plVar8 + 3);
    }
    if ((pcVar7 == "CurValue") || (iVar3 = strncmp(pcVar7,"CurValue",0x7fffffff), iVar3 == 0)) {
      if (plVar8 != (longlong *)0x0) {
        if (((longlong *)plVar8[7] != (longlong *)0x0) &&
           (lVar5 = (**(code **)(*(longlong *)plVar8[7] + 0x10))(), lVar5 != 0)) {
          plVar1 = (longlong *)plVar8[7];
          lVar5 = (**(code **)(*plVar1 + 0x30))(plVar1);
          if ((lVar5 == 0) && (lVar5 = FUN_1801022b0(plVar1 + 3), lVar5 != 0)) {
            pcVar7 = pcVar11;
            if (((longlong *)plVar8[7] != (longlong *)0x0) &&
               (lVar5 = (**(code **)(*(longlong *)plVar8[7] + 0x10))(), lVar5 != 0)) {
              plVar8 = (longlong *)plVar8[7];
              lVar5 = (**(code **)(*plVar8 + 0x30))(plVar8);
              if (lVar5 == 0) {
                pcVar7 = (char *)FUN_1801022b0(plVar8 + 3);
              }
            }
            local_70 = 0xf;
            local_78 = 0;
            local_88 = 0;
            pcVar10 = pcVar11;
            if (*pcVar7 != '\0') {
              pcVar10 = (char *)0xffffffffffffffff;
              do {
                pcVar10 = pcVar10 + 1;
              } while (pcVar7[(longlong)pcVar10] != '\0');
            }
            uVar12 = FUN_180006300(&local_88,pcVar7,pcVar10);
            puVar9 = (undefined8 *)FUN_1800e6ea0(uVar12,&local_68,&local_88);
            if (param_3 != puVar9) {
              if (0xf < (ulonglong)param_3[3]) {
                operator_delete((void *)*param_3);
              }
              param_3[3] = 0xf;
              param_3[2] = 0;
              *(undefined1 *)param_3 = 0;
              if ((ulonglong)puVar9[3] < 0x10) {
                if (puVar9[2] + 1 != 0) {
                  memmove(param_3,puVar9,puVar9[2] + 1);
                }
              }
              else {
                *param_3 = *puVar9;
                *puVar9 = 0;
              }
              param_3[2] = puVar9[2];
              param_3[3] = puVar9[3];
              puVar9[3] = 0xf;
              puVar9[2] = 0;
              *(undefined1 *)puVar9 = 0;
            }
            if (0xf < local_50) {
              operator_delete((void *)CONCAT71(uStack_67,local_68));
            }
            local_50 = 0xf;
            local_58 = 0;
            local_68 = 0;
            if (0xf < local_70) {
              operator_delete((void *)CONCAT71(uStack_87,local_88));
            }
LAB_1800e76a6:
            for (puVar9 = (undefined8 *)plVar6[7]; puVar9 != (undefined8 *)0x0;
                puVar9 = (undefined8 *)puVar9[10]) {
              plVar6 = (longlong *)(**(code **)*puVar9)(puVar9);
              if (plVar6 != (longlong *)0x0) {
                lVar5 = (**(code **)(*plVar6 + 0x30))(plVar6);
                pcVar7 = pcVar11;
                if (lVar5 == 0) {
                  pcVar7 = (char *)FUN_1801022b0(plVar6 + 3);
                }
                if (pcVar7 == "Integer") goto LAB_1800e7709;
                iVar3 = strncmp(pcVar7,"Integer",0x7fffffff);
                if (iVar3 == 0) goto LAB_1800e7709;
              }
            }
            do {
              plVar6 = (longlong *)0x0;
LAB_1800e7709:
              if (plVar6 == (longlong *)0x0) goto LAB_1800e7843;
              for (lVar5 = plVar6[0xe]; lVar5 != 0; lVar5 = *(longlong *)(lVar5 + 0x40)) {
                pcVar7 = (char *)FUN_1801022b0(lVar5 + 8);
                if ((pcVar7 == "Name") || (iVar3 = strncmp(pcVar7,"Name",0x7fffffff), iVar3 == 0)) {
                  if ((lVar5 != 0) &&
                     ((pcVar7 = (char *)FUN_1801022b0(lVar5 + 0x20), pcVar7 != (char *)0x0 &&
                      (iVar3 = _stricmp(pcVar7,"ModuleType"), iVar3 == 0)))) {
                    puVar9 = (undefined8 *)plVar6[7];
                    goto LAB_1800e77e1;
                  }
                  break;
                }
              }
              puVar9 = (undefined8 *)plVar6[10];
              if (puVar9 != (undefined8 *)0x0) {
                do {
                  plVar6 = (longlong *)(**(code **)*puVar9)(puVar9);
                  if (plVar6 != (longlong *)0x0) {
                    lVar5 = (**(code **)(*plVar6 + 0x30))(plVar6);
                    pcVar7 = pcVar11;
                    if (lVar5 == 0) {
                      pcVar7 = (char *)FUN_1801022b0(plVar6 + 3);
                    }
                    if ((pcVar7 == "Integer") ||
                       (iVar3 = strncmp(pcVar7,"Integer",0x7fffffff), iVar3 == 0))
                    goto LAB_1800e7709;
                  }
                  puVar9 = (undefined8 *)puVar9[10];
                  if (puVar9 == (undefined8 *)0x0) break;
                } while( true );
              }
            } while( true );
          }
        }
        FUN_180006300(param_3,&DAT_18021cf35,0);
        goto LAB_1800e76a6;
      }
      goto LAB_1800e7b2e;
    }
  }
  puVar9 = (undefined8 *)puVar9[10];
  goto joined_r0x0001800e74a4;
LAB_1800e77e1:
  if (puVar9 == (undefined8 *)0x0) {
LAB_1800e7843:
    local_398[0] = tinyxml2::XMLDocument::vftable;
    FUN_180104680(local_398);
    local_110 = tinyxml2::MemPoolT<104>::vftable;
    while (local_ac != 0) {
      local_ac = local_ac + -1;
      operator_delete(*(void **)(local_108 + (longlong)local_ac * 8));
    }
    local_a8 = 0;
    local_a0 = 0;
    local_98 = 0;
    if (local_108 != local_100) {
      operator_delete__(local_108);
    }
    local_110 = tinyxml2::MemPool::vftable;
    local_190 = tinyxml2::MemPoolT<112>::vftable;
    while (local_12c != 0) {
      local_12c = local_12c + -1;
      operator_delete(*(void **)(local_188 + (longlong)local_12c * 8));
    }
    local_128 = 0;
    local_120 = 0;
    local_118 = 0;
    if (local_188 != local_180) {
      operator_delete__(local_188);
    }
    local_190 = tinyxml2::MemPool::vftable;
    local_210 = tinyxml2::MemPoolT<80>::vftable;
    while (local_1ac != 0) {
      local_1ac = local_1ac + -1;
      operator_delete(*(void **)(local_208 + (longlong)local_1ac * 8));
    }
    local_1a8 = 0;
    local_1a0 = 0;
    local_198 = 0;
    if (local_208 != local_200) {
      operator_delete__(local_208);
    }
    local_210 = tinyxml2::MemPool::vftable;
    local_290 = tinyxml2::MemPoolT<120>::vftable;
    while (local_22c != 0) {
      local_22c = local_22c + -1;
      operator_delete(*(void **)(local_288 + (longlong)local_22c * 8));
    }
    local_228 = 0;
    local_220 = 0;
    local_218 = 0;
    if (local_288 != local_280) {
      operator_delete__(local_288);
    }
    local_290 = tinyxml2::MemPool::vftable;
    if (local_2f0 != local_2e8) {
      operator_delete__(local_2f0);
    }
    if ((local_320[0] & 0x200) != 0) {
      operator_delete__(local_318);
    }
    local_320[0] = 0;
    local_318 = (void *)0x0;
    pvStack_310 = (void *)0x0;
    local_398[0] = tinyxml2::XMLNode::vftable;
    FUN_180102a40(local_398);
    if (local_388 != 0) {
      if (local_398 == *(undefined ****)(local_388 + 0x38)) {
        *(undefined ***)(local_388 + 0x38) = (*(undefined ****)(local_388 + 0x38))[10];
      }
      if (local_398 == *(undefined ****)(local_388 + 0x40)) {
        *(undefined ***)(local_388 + 0x40) = (*(undefined ****)(local_388 + 0x40))[9];
      }
      if (local_350 != 0) {
        *(longlong *)(local_350 + 0x50) = local_348;
      }
      if (local_348 != 0) {
        *(longlong *)(local_348 + 0x48) = local_350;
      }
      local_348 = 0;
      local_350 = 0;
      local_388 = 0;
    }
    if ((local_380 & 0x200) == 0) {
      return 0;
    }
    operator_delete__(local_378);
    return 0;
  }
  plVar6 = (longlong *)(**(code **)*puVar9)(puVar9);
  if (plVar6 != (longlong *)0x0) {
    lVar5 = (**(code **)(*plVar6 + 0x30))(plVar6);
    pcVar7 = pcVar11;
    if (lVar5 == 0) {
      pcVar7 = (char *)FUN_1801022b0(plVar6 + 3);
    }
    if ((pcVar7 == "CurValue") || (iVar3 = strncmp(pcVar7,"CurValue",0x7fffffff), iVar3 == 0)) {
      if (plVar6 != (longlong *)0x0) {
        uVar12 = FUN_180103c10(plVar6);
        *param_4 = uVar12;
      }
      goto LAB_1800e7843;
    }
  }
  puVar9 = (undefined8 *)puVar9[10];
  goto LAB_1800e77e1;
LAB_1800e7290:
  plVar6 = (longlong *)0x0;
joined_r0x0001800e7296:
  if (plVar6 != (longlong *)0x0) {
    for (lVar5 = plVar6[0xe]; lVar5 != 0; lVar5 = *(longlong *)(lVar5 + 0x40)) {
      pcVar7 = (char *)FUN_1801022b0(lVar5 + 8);
      if ((pcVar7 == "Name") || (iVar3 = strncmp(pcVar7,"Name",0x7fffffff), iVar3 == 0)) {
        if (((lVar5 != 0) && (pcVar7 = (char *)FUN_1801022b0(lVar5 + 0x20), pcVar7 != (char *)0x0))
           && (iVar3 = _stricmp(pcVar7,"Base"), iVar3 == 0)) {
          for (puVar9 = (undefined8 *)plVar6[7]; puVar9 != (undefined8 *)0x0;
              puVar9 = (undefined8 *)puVar9[10]) {
            plVar8 = (longlong *)(**(code **)*puVar9)(puVar9);
            if (plVar8 != (longlong *)0x0) {
              lVar5 = (**(code **)(*plVar8 + 0x30))(plVar8);
              pcVar7 = pcVar11;
              if (lVar5 == 0) {
                pcVar7 = (char *)FUN_1801022b0(plVar8 + 3);
              }
              if (pcVar7 == "String") goto LAB_1800e73ca;
              iVar3 = strncmp(pcVar7,"String",0x7fffffff);
              if (iVar3 == 0) goto LAB_1800e73ca;
            }
          }
          do {
            plVar8 = (longlong *)0x0;
LAB_1800e73ca:
            if (plVar8 == (longlong *)0x0) goto LAB_1800e7b2e;
            for (lVar5 = plVar8[0xe]; lVar5 != 0; lVar5 = *(longlong *)(lVar5 + 0x40)) {
              pcVar7 = (char *)FUN_1801022b0(lVar5 + 8);
              if ((pcVar7 == "Name") || (iVar3 = strncmp(pcVar7,"Name",0x7fffffff), iVar3 == 0)) {
                if ((lVar5 != 0) &&
                   ((pcVar7 = (char *)FUN_1801022b0(lVar5 + 0x20), pcVar7 != (char *)0x0 &&
                    (iVar3 = _stricmp(pcVar7,"ModuleDisplayName"), iVar3 == 0)))) {
                  puVar9 = (undefined8 *)plVar8[7];
                  goto joined_r0x0001800e74a4;
                }
                break;
              }
            }
            puVar9 = (undefined8 *)plVar8[10];
            if (puVar9 != (undefined8 *)0x0) {
              do {
                plVar8 = (longlong *)(**(code **)*puVar9)(puVar9);
                if (plVar8 != (longlong *)0x0) {
                  lVar5 = (**(code **)(*plVar8 + 0x30))(plVar8);
                  pcVar7 = pcVar11;
                  if (lVar5 == 0) {
                    pcVar7 = (char *)FUN_1801022b0(plVar8 + 3);
                  }
                  if ((pcVar7 == "String") ||
                     (iVar3 = strncmp(pcVar7,"String",0x7fffffff), iVar3 == 0)) goto LAB_1800e73ca;
                }
                puVar9 = (undefined8 *)puVar9[10];
                if (puVar9 == (undefined8 *)0x0) break;
              } while( true );
            }
          } while( true );
        }
        break;
      }
    }
    for (puVar9 = (undefined8 *)plVar6[10]; puVar9 != (undefined8 *)0x0;
        puVar9 = (undefined8 *)puVar9[10]) {
      plVar6 = (longlong *)(**(code **)*puVar9)(puVar9);
      if (plVar6 != (longlong *)0x0) {
        lVar5 = (**(code **)(*plVar6 + 0x30))(plVar6);
        pcVar7 = pcVar11;
        if (lVar5 == 0) {
          pcVar7 = (char *)FUN_1801022b0(plVar6 + 3);
        }
        if ((pcVar7 == "Category") || (iVar3 = strncmp(pcVar7,"Category",0x7fffffff), iVar3 == 0))
        goto joined_r0x0001800e7296;
      }
    }
    plVar6 = (longlong *)0x0;
    goto joined_r0x0001800e7296;
  }
LAB_1800e7b2e:
  FUN_180104570(local_398);
  return 0xe0000207;
}

