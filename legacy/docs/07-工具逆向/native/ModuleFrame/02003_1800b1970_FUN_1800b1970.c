
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Type propagation algorithm not settling */

void FUN_1800b1970(code **param_1)

{
  longlong *plVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  code *pcVar6;
  char cVar7;
  code *pcVar8;
  undefined1 *puVar9;
  code *pcVar10;
  code *pcVar11;
  code **ppcVar12;
  code *pcVar13;
  code *pcVar14;
  undefined1 auStack_238 [32];
  code *local_218;
  code *local_210;
  code *local_208;
  code *local_200;
  code *local_1f8;
  code **local_1f0;
  code *local_1e8 [4];
  undefined1 local_1c8 [368];
  longlong *local_58 [4];
  ulonglong local_38;
  
  local_1e8[1] = (code *)0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_238;
  if ((code *)0x1 < param_1[1]) {
    local_200 = (code *)0x0;
    local_1f0 = param_1;
    pcVar8 = (code *)FUN_180070420(param_1,0,0);
    local_218 = FUN_180081ce0;
    local_208 = pcVar8;
    FUN_1801e9048(local_1e8 + 2,0x10,0x1a,FUN_18006e4d0);
    pcVar10 = (code *)0x0;
    local_1f8 = (code *)0x0;
    pcVar11 = param_1[1];
    while (pcVar11 != (code *)0x0) {
      plVar1 = *(longlong **)*param_1;
      lVar2 = *plVar1;
      lVar3 = *(longlong *)pcVar8;
      if (&local_208 != param_1) {
        if (local_200 == (code *)0x492492492492491) {
          std::_Xlength_error("list<T> too long");
          pcVar11 = (code *)swi(3);
          (*pcVar11)();
          return;
        }
        local_200 = local_200 + 1;
        param_1[1] = param_1[1] + -1;
      }
      *(longlong *)plVar1[1] = lVar2;
      **(longlong **)(lVar2 + 8) = lVar3;
      **(longlong **)(lVar3 + 8) = (longlong)plVar1;
      lVar4 = *(longlong *)(lVar3 + 8);
      *(undefined8 *)(lVar3 + 8) = *(undefined8 *)(lVar2 + 8);
      *(longlong *)(lVar2 + 8) = plVar1[1];
      plVar1[1] = lVar4;
      local_1e8[0] = (code *)0x0;
      if (pcVar10 == (code *)0x0) {
LAB_1800b1c34:
        ppcVar12 = local_1e8 + (longlong)local_1e8[0] * 2 + 2;
        pcVar14 = pcVar8;
        if (ppcVar12 != &local_208) {
          pcVar14 = *ppcVar12;
          *ppcVar12 = pcVar8;
          pcVar11 = *(code **)(local_1c8 + (longlong)local_1e8[0] * 0x10 + -8);
          *(code **)(local_1c8 + (longlong)local_1e8[0] * 0x10 + -8) = local_200;
          local_208 = pcVar14;
          local_200 = pcVar11;
        }
        if (local_1e8[0] == pcVar10) {
          local_1f8 = pcVar10 + 1;
          pcVar10 = local_1f8;
        }
      }
      else {
        ppcVar12 = local_1e8;
        do {
          ppcVar12 = (code **)((longlong)ppcVar12 + 0x10);
          if (ppcVar12[1] == (code *)0x0) break;
          pcVar11 = local_1e8[0];
          if (&local_208 != ppcVar12) {
            pcVar10 = *ppcVar12;
            pcVar14 = *(code **)pcVar10;
            pcVar6 = *(code **)pcVar8;
            pcVar13 = pcVar8;
            while (local_1e8[0] = pcVar11, pcVar14 != pcVar10) {
              pcVar13 = local_208;
              if (pcVar6 == pcVar8) goto LAB_1800b1b47;
              cVar7 = FUN_1800af680(pcVar6 + 0x10,pcVar14 + 0x10);
              if (cVar7 == '\0') {
                pcVar14 = *(code **)pcVar14;
                pcVar13 = local_208;
                pcVar11 = local_1e8[0];
              }
              else {
                pcVar11 = *(code **)pcVar6;
                local_210 = (code *)0x1;
                local_218 = pcVar11;
                FUN_1800b1d80(ppcVar12,pcVar14,&local_208,pcVar6);
                pcVar6 = pcVar11;
                pcVar13 = local_208;
                pcVar11 = local_1e8[0];
              }
            }
            if (pcVar6 != pcVar8) {
              local_218 = pcVar8;
              local_210 = local_200;
              FUN_1800b1d80(ppcVar12,pcVar10,&local_208,pcVar6);
              pcVar13 = local_208;
            }
LAB_1800b1b47:
            pcVar8 = *ppcVar12;
            *ppcVar12 = pcVar13;
            pcVar14 = ppcVar12[1];
            ppcVar12[1] = local_200;
            pcVar10 = local_1f8;
            local_208 = pcVar8;
            local_200 = pcVar14;
          }
          local_1e8[0] = pcVar11 + 1;
        } while (pcVar11 + 1 < pcVar10);
        plVar1 = local_58[0];
        param_1 = local_1f0;
        if (local_1e8[0] != (code *)0x19) goto LAB_1800b1c34;
        plVar5 = (longlong *)*local_58[0];
        pcVar11 = *(code **)pcVar8;
        pcVar14 = pcVar8;
        while (pcVar10 = local_1f8, param_1 = local_1f0, plVar5 != plVar1) {
          pcVar14 = local_208;
          if (pcVar11 == pcVar8) goto LAB_1800b1c86;
          cVar7 = FUN_1800af680(pcVar11 + 0x10,plVar5 + 2);
          if (cVar7 == '\0') {
            plVar5 = (longlong *)*plVar5;
            pcVar14 = local_208;
          }
          else {
            pcVar10 = *(code **)pcVar11;
            local_210 = (code *)0x1;
            local_218 = pcVar10;
            FUN_1800b1d80(local_58,plVar5,&local_208,pcVar11);
            pcVar11 = pcVar10;
            pcVar14 = local_208;
          }
        }
        if (pcVar11 != pcVar8) {
          local_218 = pcVar8;
          local_210 = local_200;
          FUN_1800b1d80(local_58,plVar1,&local_208,pcVar11);
          pcVar10 = local_1f8;
          pcVar14 = local_208;
          param_1 = local_1f0;
        }
      }
LAB_1800b1c86:
      pcVar8 = pcVar14;
      pcVar11 = param_1[1];
    }
    if ((code *)0x1 < pcVar10) {
      puVar9 = local_1c8;
      pcVar11 = pcVar10 + -1;
      do {
        if (puVar9 + -0x10 != puVar9) {
          FUN_1800b1e30(puVar9);
        }
        puVar9 = puVar9 + 0x10;
        pcVar11 = pcVar11 + -1;
      } while (pcVar11 != (code *)0x0);
    }
    ppcVar12 = local_1e8 + (longlong)pcVar10 * 2;
    if ((param_1 != ppcVar12) && (local_1e8[(longlong)pcVar10 * 2 + 1] != (code *)0x0)) {
      local_218 = *ppcVar12;
      local_210 = local_1e8[(longlong)pcVar10 * 2 + 1];
      FUN_1800b1d80(param_1,*(undefined8 *)*param_1,ppcVar12,*(longlong *)local_218);
    }
    _eh_vector_destructor_iterator_(local_1e8 + 2,0x10,0x1a,FUN_180081ce0);
    pcVar11 = *(code **)pcVar8;
    *(code **)pcVar8 = pcVar8;
    *(code **)(pcVar8 + 8) = pcVar8;
    while (pcVar11 != pcVar8) {
      pcVar10 = *(code **)pcVar11;
      operator_delete(pcVar11);
      pcVar11 = pcVar10;
    }
    operator_delete(pcVar8);
  }
  return;
}

