
char * FUN_1800e7b70(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined4 *param_4)

{
  longlong *plVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  longlong *plVar6;
  char *pcVar7;
  longlong *plVar8;
  undefined1 *puVar9;
  undefined8 *puVar10;
  char *pcVar11;
  char *pcVar12;
  undefined4 uVar13;
  undefined **local_338 [2];
  longlong local_328;
  uint local_320;
  void *local_318;
  undefined8 *local_300;
  longlong local_2f0;
  longlong local_2e8;
  int local_2cc;
  uint local_2c0 [2];
  void *local_2b8;
  void *pvStack_2b0;
  undefined1 *local_290;
  undefined1 local_288 [88];
  undefined **local_230;
  undefined1 *local_228;
  undefined1 local_220 [84];
  int local_1cc;
  undefined8 local_1c8;
  undefined8 local_1c0;
  undefined8 local_1b8;
  undefined **local_1b0;
  undefined1 *local_1a8;
  undefined1 local_1a0 [84];
  int local_14c;
  undefined8 local_148;
  undefined8 local_140;
  undefined8 local_138;
  undefined **local_130;
  undefined1 *local_128;
  undefined1 local_120 [84];
  int local_cc;
  undefined8 local_c8;
  undefined8 local_c0;
  undefined8 local_b8;
  undefined **local_b0;
  undefined1 *local_a8;
  undefined1 local_a0 [84];
  int local_4c;
  undefined8 local_48;
  undefined8 local_40;
  undefined8 local_38;
  
  pcVar12 = (char *)0x0;
  FUN_1801043c0(local_338);
  FUN_1801047e0(local_338,param_2);
  if (local_2cc != 0) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      if (local_2b8 == pvStack_2b0) {
        puVar9 = &DAT_18021cf35;
      }
      else {
        puVar9 = (undefined1 *)FUN_1801022b0(local_2c0);
      }
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,4,"[%s@%d] Open xml failed, error=%s",
                    "CQueryConfigParam::QueryModuleConfigParam_V320",0x166,puVar9);
    }
    pcVar12 = (char *)0xe0000204;
    goto LAB_1800e8574;
  }
  for (; local_300 != (undefined8 *)0x0; local_300 = (undefined8 *)local_300[10]) {
    lVar5 = (**(code **)*local_300)(local_300);
    if (lVar5 != 0) {
      puVar10 = *(undefined8 **)(lVar5 + 0x38);
      goto joined_r0x0001800e7c62;
    }
  }
  cVar2 = FUN_18001dbc0(4);
  if (cVar2 != '\0') {
    uVar4 = FUN_18001db50();
    uVar13 = 0x16e;
    pcVar12 = "[%s@%d] Root element is null";
    goto LAB_1800e855a;
  }
  goto LAB_1800e856e;
joined_r0x0001800e7c62:
  if (puVar10 == (undefined8 *)0x0) goto LAB_1800e8514;
  plVar6 = (longlong *)(**(code **)*puVar10)(puVar10);
  if (plVar6 != (longlong *)0x0) {
    lVar5 = (**(code **)(*plVar6 + 0x30))(plVar6);
    pcVar7 = pcVar12;
    if (lVar5 == 0) {
      pcVar7 = (char *)FUN_1801022b0(plVar6 + 3);
    }
    if ((pcVar7 == "Categorys") || (iVar3 = strncmp(pcVar7,"Categorys",0x7fffffff), iVar3 == 0)) {
      if (plVar6 != (longlong *)0x0) {
        for (puVar10 = (undefined8 *)plVar6[7]; puVar10 != (undefined8 *)0x0;
            puVar10 = (undefined8 *)puVar10[10]) {
          plVar6 = (longlong *)(**(code **)*puVar10)(puVar10);
          if (plVar6 != (longlong *)0x0) {
            lVar5 = (**(code **)(*plVar6 + 0x30))(plVar6);
            pcVar7 = pcVar12;
            if (lVar5 == 0) {
              pcVar7 = (char *)FUN_1801022b0(plVar6 + 3);
            }
            if (pcVar7 == "Category") goto LAB_1800e7d33;
            iVar3 = strncmp(pcVar7,"Category",0x7fffffff);
            if (iVar3 == 0) goto LAB_1800e7d33;
          }
        }
        do {
          plVar6 = (longlong *)0x0;
LAB_1800e7d33:
          if (plVar6 == (longlong *)0x0) goto LAB_1800e856e;
          for (lVar5 = plVar6[0xe]; lVar5 != 0; lVar5 = *(longlong *)(lVar5 + 0x40)) {
            pcVar7 = (char *)FUN_1801022b0(lVar5 + 8);
            if ((pcVar7 == "Name") || (iVar3 = strncmp(pcVar7,"Name",0x7fffffff), iVar3 == 0)) {
              if ((lVar5 != 0) &&
                 ((pcVar7 = (char *)FUN_1801022b0(lVar5 + 0x20), pcVar7 != (char *)0x0 &&
                  (iVar3 = _stricmp(pcVar7,"Base"), iVar3 == 0)))) {
                puVar10 = (undefined8 *)plVar6[7];
                goto joined_r0x0001800e7e0a;
              }
              break;
            }
          }
          puVar10 = (undefined8 *)plVar6[10];
          if (puVar10 != (undefined8 *)0x0) {
            do {
              plVar6 = (longlong *)(**(code **)*puVar10)(puVar10);
              if (plVar6 != (longlong *)0x0) {
                lVar5 = (**(code **)(*plVar6 + 0x30))(plVar6);
                pcVar7 = pcVar12;
                if (lVar5 == 0) {
                  pcVar7 = (char *)FUN_1801022b0(plVar6 + 3);
                }
                if ((pcVar7 == "Category") ||
                   (iVar3 = strncmp(pcVar7,"Category",0x7fffffff), iVar3 == 0)) goto LAB_1800e7d33;
              }
              puVar10 = (undefined8 *)puVar10[10];
              if (puVar10 == (undefined8 *)0x0) break;
            } while( true );
          }
        } while( true );
      }
      goto LAB_1800e8514;
    }
  }
  puVar10 = (undefined8 *)puVar10[10];
  goto joined_r0x0001800e7c62;
joined_r0x0001800e7e0a:
  if (puVar10 == (undefined8 *)0x0) goto LAB_1800e856e;
  plVar6 = (longlong *)(**(code **)*puVar10)(puVar10);
  if (plVar6 != (longlong *)0x0) {
    lVar5 = (**(code **)(*plVar6 + 0x30))(plVar6);
    pcVar7 = pcVar12;
    if (lVar5 == 0) {
      pcVar7 = (char *)FUN_1801022b0(plVar6 + 3);
    }
    if ((pcVar7 == "Items") || (iVar3 = strncmp(pcVar7,"Items",0x7fffffff), iVar3 == 0)) {
      if (plVar6 != (longlong *)0x0) {
        for (puVar10 = (undefined8 *)plVar6[7]; puVar10 != (undefined8 *)0x0;
            puVar10 = (undefined8 *)puVar10[10]) {
          plVar8 = (longlong *)(**(code **)*puVar10)(puVar10);
          if (plVar8 != (longlong *)0x0) {
            lVar5 = (**(code **)(*plVar8 + 0x30))(plVar8);
            pcVar7 = pcVar12;
            if (lVar5 == 0) {
              pcVar7 = (char *)FUN_1801022b0(plVar8 + 3);
            }
            if (pcVar7 == "String") goto LAB_1800e7eda;
            iVar3 = strncmp(pcVar7,"String",0x7fffffff);
            if (iVar3 == 0) goto LAB_1800e7eda;
          }
        }
        do {
          plVar8 = (longlong *)0x0;
LAB_1800e7eda:
          if (plVar8 == (longlong *)0x0) break;
          for (lVar5 = plVar8[0xe]; lVar5 != 0; lVar5 = *(longlong *)(lVar5 + 0x40)) {
            pcVar7 = (char *)FUN_1801022b0(lVar5 + 8);
            if ((pcVar7 == "Name") || (iVar3 = strncmp(pcVar7,"Name",0x7fffffff), iVar3 == 0)) {
              if ((lVar5 != 0) &&
                 ((pcVar7 = (char *)FUN_1801022b0(lVar5 + 0x20), pcVar7 != (char *)0x0 &&
                  (iVar3 = _stricmp(pcVar7,"ModuleDisplayName"), iVar3 == 0)))) {
                puVar10 = (undefined8 *)plVar8[7];
                goto LAB_1800e7fb8;
              }
              break;
            }
          }
          puVar10 = (undefined8 *)plVar8[10];
          if (puVar10 != (undefined8 *)0x0) {
            do {
              plVar8 = (longlong *)(**(code **)*puVar10)(puVar10);
              if (plVar8 != (longlong *)0x0) {
                lVar5 = (**(code **)(*plVar8 + 0x30))(plVar8);
                pcVar7 = pcVar12;
                if (lVar5 == 0) {
                  pcVar7 = (char *)FUN_1801022b0(plVar8 + 3);
                }
                if ((pcVar7 == "String") ||
                   (iVar3 = strncmp(pcVar7,"String",0x7fffffff), iVar3 == 0)) goto LAB_1800e7eda;
              }
              puVar10 = (undefined8 *)puVar10[10];
              if (puVar10 == (undefined8 *)0x0) break;
            } while( true );
          }
        } while( true );
      }
      goto LAB_1800e856e;
    }
  }
  puVar10 = (undefined8 *)puVar10[10];
  goto joined_r0x0001800e7e0a;
LAB_1800e7fb8:
  if (puVar10 == (undefined8 *)0x0) goto LAB_1800e856e;
  plVar8 = (longlong *)(**(code **)*puVar10)(puVar10);
  if (plVar8 != (longlong *)0x0) {
    lVar5 = (**(code **)(*plVar8 + 0x30))(plVar8);
    pcVar7 = pcVar12;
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
            pcVar7 = pcVar12;
            if (((longlong *)plVar8[7] != (longlong *)0x0) &&
               (lVar5 = (**(code **)(*(longlong *)plVar8[7] + 0x10))(), lVar5 != 0)) {
              plVar8 = (longlong *)plVar8[7];
              lVar5 = (**(code **)(*plVar8 + 0x30))(plVar8);
              if (lVar5 == 0) {
                pcVar7 = (char *)FUN_1801022b0(plVar8 + 3);
              }
            }
            pcVar11 = pcVar12;
            if (*pcVar7 != '\0') {
              pcVar11 = (char *)0xffffffffffffffff;
              do {
                pcVar11 = pcVar11 + 1;
              } while (pcVar7[(longlong)pcVar11] != '\0');
            }
LAB_1800e80ad:
            FUN_180006300(param_3,pcVar7,pcVar11);
            for (puVar10 = (undefined8 *)plVar6[7]; puVar10 != (undefined8 *)0x0;
                puVar10 = (undefined8 *)puVar10[10]) {
              plVar6 = (longlong *)(**(code **)*puVar10)(puVar10);
              if (plVar6 != (longlong *)0x0) {
                lVar5 = (**(code **)(*plVar6 + 0x30))(plVar6);
                pcVar7 = pcVar12;
                if (lVar5 == 0) {
                  pcVar7 = (char *)FUN_1801022b0(plVar6 + 3);
                }
                if (pcVar7 == "Integer") goto LAB_1800e8118;
                iVar3 = strncmp(pcVar7,"Integer",0x7fffffff);
                if (iVar3 == 0) goto LAB_1800e8118;
              }
            }
            do {
              plVar6 = (longlong *)0x0;
LAB_1800e8118:
              if (plVar6 == (longlong *)0x0) goto LAB_1800e825d;
              for (lVar5 = plVar6[0xe]; lVar5 != 0; lVar5 = *(longlong *)(lVar5 + 0x40)) {
                pcVar7 = (char *)FUN_1801022b0(lVar5 + 8);
                if ((pcVar7 == "Name") || (iVar3 = strncmp(pcVar7,"Name",0x7fffffff), iVar3 == 0)) {
                  if ((lVar5 != 0) &&
                     ((pcVar7 = (char *)FUN_1801022b0(lVar5 + 0x20), pcVar7 != (char *)0x0 &&
                      (iVar3 = _stricmp(pcVar7,"ModuleType"), iVar3 == 0)))) {
                    puVar10 = (undefined8 *)plVar6[7];
                    goto LAB_1800e81f1;
                  }
                  break;
                }
              }
              puVar10 = (undefined8 *)plVar6[10];
              if (puVar10 != (undefined8 *)0x0) {
                do {
                  plVar6 = (longlong *)(**(code **)*puVar10)(puVar10);
                  if (plVar6 != (longlong *)0x0) {
                    lVar5 = (**(code **)(*plVar6 + 0x30))(plVar6);
                    pcVar7 = pcVar12;
                    if (lVar5 == 0) {
                      pcVar7 = (char *)FUN_1801022b0(plVar6 + 3);
                    }
                    if ((pcVar7 == "Integer") ||
                       (iVar3 = strncmp(pcVar7,"Integer",0x7fffffff), iVar3 == 0))
                    goto LAB_1800e8118;
                  }
                  puVar10 = (undefined8 *)puVar10[10];
                  if (puVar10 == (undefined8 *)0x0) break;
                } while( true );
              }
            } while( true );
          }
        }
        pcVar7 = "";
        pcVar11 = (char *)0x0;
        goto LAB_1800e80ad;
      }
      goto LAB_1800e856e;
    }
  }
  puVar10 = (undefined8 *)puVar10[10];
  goto LAB_1800e7fb8;
LAB_1800e81f1:
  if (puVar10 == (undefined8 *)0x0) {
LAB_1800e825d:
    pcVar12 = (char *)0xe0000207;
LAB_1800e8263:
    local_338[0] = tinyxml2::XMLDocument::vftable;
    FUN_180104680(local_338);
    local_b0 = tinyxml2::MemPoolT<104>::vftable;
    while (local_4c != 0) {
      local_4c = local_4c + -1;
      operator_delete(*(void **)(local_a8 + (longlong)local_4c * 8));
    }
    local_48 = 0;
    local_40 = 0;
    local_38 = 0;
    if (local_a8 != local_a0) {
      operator_delete__(local_a8);
    }
    local_b0 = tinyxml2::MemPool::vftable;
    local_130 = tinyxml2::MemPoolT<112>::vftable;
    while (local_cc != 0) {
      local_cc = local_cc + -1;
      operator_delete(*(void **)(local_128 + (longlong)local_cc * 8));
    }
    local_c8 = 0;
    local_c0 = 0;
    local_b8 = 0;
    if (local_128 != local_120) {
      operator_delete__(local_128);
    }
    local_130 = tinyxml2::MemPool::vftable;
    local_1b0 = tinyxml2::MemPoolT<80>::vftable;
    while (local_14c != 0) {
      local_14c = local_14c + -1;
      operator_delete(*(void **)(local_1a8 + (longlong)local_14c * 8));
    }
    local_148 = 0;
    local_140 = 0;
    local_138 = 0;
    if (local_1a8 != local_1a0) {
      operator_delete__(local_1a8);
    }
    local_1b0 = tinyxml2::MemPool::vftable;
    local_230 = tinyxml2::MemPoolT<120>::vftable;
    while (local_1cc != 0) {
      local_1cc = local_1cc + -1;
      operator_delete(*(void **)(local_228 + (longlong)local_1cc * 8));
    }
    local_1c8 = 0;
    local_1c0 = 0;
    local_1b8 = 0;
    if (local_228 != local_220) {
      operator_delete__(local_228);
    }
    local_230 = tinyxml2::MemPool::vftable;
    if (local_290 != local_288) {
      operator_delete__(local_290);
    }
    if ((local_2c0[0] & 0x200) != 0) {
      operator_delete__(local_2b8);
    }
    local_2c0[0] = 0;
    local_2b8 = (void *)0x0;
    pvStack_2b0 = (void *)0x0;
    local_338[0] = tinyxml2::XMLNode::vftable;
    FUN_180102a40(local_338);
    if (local_328 != 0) {
      if (local_338 == *(undefined ****)(local_328 + 0x38)) {
        *(undefined ***)(local_328 + 0x38) = (*(undefined ****)(local_328 + 0x38))[10];
      }
      if (local_338 == *(undefined ****)(local_328 + 0x40)) {
        *(undefined ***)(local_328 + 0x40) = (*(undefined ****)(local_328 + 0x40))[9];
      }
      if (local_2f0 != 0) {
        *(longlong *)(local_2f0 + 0x50) = local_2e8;
      }
      if (local_2e8 != 0) {
        *(longlong *)(local_2e8 + 0x48) = local_2f0;
      }
      local_2e8 = 0;
      local_2f0 = 0;
      local_328 = 0;
    }
    if ((local_320 & 0x200) == 0) {
      return pcVar12;
    }
    operator_delete__(local_318);
    return pcVar12;
  }
  plVar6 = (longlong *)(**(code **)*puVar10)(puVar10);
  if (plVar6 != (longlong *)0x0) {
    lVar5 = (**(code **)(*plVar6 + 0x30))(plVar6);
    pcVar7 = pcVar12;
    if (lVar5 == 0) {
      pcVar7 = (char *)FUN_1801022b0(plVar6 + 3);
    }
    if ((pcVar7 == "CurValue") || (iVar3 = strncmp(pcVar7,"CurValue",0x7fffffff), iVar3 == 0)) {
      if (plVar6 != (longlong *)0x0) {
        uVar13 = FUN_180103c10(plVar6);
        *param_4 = uVar13;
        goto LAB_1800e8263;
      }
      goto LAB_1800e825d;
    }
  }
  puVar10 = (undefined8 *)puVar10[10];
  goto LAB_1800e81f1;
LAB_1800e8514:
  cVar2 = FUN_18001dbc0(4);
  if (cVar2 != '\0') {
    uVar4 = FUN_18001db50();
    uVar13 = 0x176;
    pcVar12 = "[%s@%d] Categorys element is null";
LAB_1800e855a:
    FUN_180015b40(uVar4,4,pcVar12,"CQueryConfigParam::QueryModuleConfigParam_V320",uVar13);
  }
LAB_1800e856e:
  pcVar12 = (char *)0xe0000207;
LAB_1800e8574:
  FUN_180104570(local_338);
  return pcVar12;
}

