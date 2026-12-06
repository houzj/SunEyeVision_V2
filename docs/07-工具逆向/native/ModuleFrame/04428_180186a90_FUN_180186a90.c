
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180186a90(longlong param_1,undefined8 param_2)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  longlong *plVar4;
  longlong *plVar5;
  uint uVar6;
  undefined8 **ppuVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  undefined8 *_Buf2;
  longlong *plVar12;
  undefined8 *puVar13;
  ulonglong _Size;
  ulonglong uVar14;
  undefined8 *puVar15;
  undefined1 auStack_158 [32];
  undefined4 local_138;
  void **local_130;
  undefined1 local_128 [8];
  undefined8 *local_120;
  undefined8 local_118;
  int local_110;
  undefined8 *local_108 [2];
  undefined8 *local_f8;
  int local_f0;
  longlong *local_e8;
  undefined8 local_e0;
  longlong local_d8;
  undefined8 *local_d0;
  undefined8 local_c8;
  undefined1 local_c0;
  undefined7 uStack_bf;
  undefined8 local_b0;
  ulonglong local_a8;
  void *local_a0 [3];
  ulonglong local_88;
  undefined1 local_80 [56];
  ulonglong local_48;
  
  local_c8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_158;
  if (*(longlong *)(param_1 + 0x80) != 0) {
    local_120 = (undefined8 *)0x0;
    local_118 = 0;
    local_e0 = param_2;
    local_d8 = param_1;
    local_120 = (undefined8 *)FUN_180020380(&local_120);
    local_a8 = 0xf;
    local_b0 = 0;
    local_c0 = 0;
    FUN_180006300(&local_c0,"google.protobuf.MessageOptions",0x1e);
    local_138 = CONCAT31(local_138._1_3_,DAT_1802b1584);
    FUN_180091c70(&local_120,local_108,0,&local_c0);
    if (0xf < local_a8) {
      operator_delete((void *)CONCAT71(uStack_bf,local_c0));
    }
    local_a8 = 0xf;
    local_b0 = 0;
    local_c0 = 0;
    FUN_180006300(&local_c0,"google.protobuf.FileOptions",0x1b);
    local_138 = CONCAT31(local_138._1_3_,DAT_1802b1584);
    FUN_180091c70(&local_120,local_108,0,&local_c0);
    if (0xf < local_a8) {
      operator_delete((void *)CONCAT71(uStack_bf,local_c0));
    }
    local_a8 = 0xf;
    local_b0 = 0;
    local_c0 = 0;
    FUN_180006300(&local_c0,"google.protobuf.FieldOptions",0x1c);
    local_138 = CONCAT31(local_138._1_3_,DAT_1802b1584);
    FUN_180091c70(&local_120,local_108,0,&local_c0);
    if (0xf < local_a8) {
      operator_delete((void *)CONCAT71(uStack_bf,local_c0));
    }
    local_a8 = 0xf;
    local_b0 = 0;
    local_c0 = 0;
    FUN_180006300(&local_c0,"google.protobuf.EnumOptions",0x1b);
    local_138 = CONCAT31(local_138._1_3_,DAT_1802b1584);
    FUN_180091c70(&local_120,local_108,0,&local_c0);
    if (0xf < local_a8) {
      operator_delete((void *)CONCAT71(uStack_bf,local_c0));
    }
    local_a8 = 0xf;
    local_b0 = 0;
    local_c0 = 0;
    FUN_180006300(&local_c0,"google.protobuf.EnumValueOptions",0x20);
    local_138 = CONCAT31(local_138._1_3_,DAT_1802b1584);
    FUN_180091c70(&local_120,local_108,0,&local_c0);
    if (0xf < local_a8) {
      operator_delete((void *)CONCAT71(uStack_bf,local_c0));
    }
    local_a8 = 0xf;
    local_b0 = 0;
    local_c0 = 0;
    FUN_180006300(&local_c0,"google.protobuf.ServiceOptions",0x1e);
    local_138 = CONCAT31(local_138._1_3_,DAT_1802b1584);
    FUN_180091c70(&local_120,local_108,0,&local_c0);
    if (0xf < local_a8) {
      operator_delete((void *)CONCAT71(uStack_bf,local_c0));
    }
    local_a8 = 0xf;
    local_b0 = 0;
    local_c0 = 0;
    FUN_180006300(&local_c0,"google.protobuf.MethodOptions",0x1d);
    local_138 = CONCAT31(local_138._1_3_,DAT_1802b1584);
    FUN_180091c70(&local_120,local_108,0,&local_c0);
    if (0xf < local_a8) {
      operator_delete((void *)CONCAT71(uStack_bf,local_c0));
    }
    local_a8 = 0xf;
    local_b0 = 0;
    local_c0 = 0;
    FUN_180006300(&local_c0,"google.protobuf.StreamOptions");
    local_138 = CONCAT31(local_138._1_3_,DAT_1802b1584);
    FUN_180091c70(&local_120,local_108,0,&local_c0);
    if (0xf < local_a8) {
      operator_delete((void *)CONCAT71(uStack_bf,local_c0));
    }
    plVar12 = (longlong *)**(longlong **)(param_1 + 0x78);
    puVar11 = local_120;
    if (plVar12 != *(longlong **)(param_1 + 0x78)) {
      local_f8 = local_120;
      do {
        local_110 = 0;
        puVar8 = (undefined8 *)plVar12[4];
        local_f0 = *(int *)(puVar8 + 0xf);
        if (0 < *(int *)(puVar8 + 0xf)) {
          local_e8 = (longlong *)(puVar8[0x11] + 0x50);
          do {
            puVar8 = *(undefined8 **)(*local_e8 + 8);
            if (*(char *)((longlong)puVar11[1] + 0x19) == '\0') {
              uVar14 = puVar8[3];
              uVar2 = puVar8[2];
              puVar13 = (undefined8 *)puVar11[1];
              puVar15 = puVar11;
              do {
                puVar11 = puVar13 + 4;
                _Buf2 = puVar8;
                if (0xf < uVar14) {
                  _Buf2 = (undefined8 *)*puVar8;
                }
                uVar3 = puVar13[6];
                if (0xf < (ulonglong)puVar13[7]) {
                  puVar11 = (undefined8 *)*puVar11;
                }
                _Size = uVar2;
                if (uVar3 < uVar2) {
                  _Size = uVar3;
                }
                if (_Size == 0) {
                  uVar6 = 0;
                }
                else {
                  uVar6 = memcmp(puVar11,_Buf2,_Size);
                }
                if (uVar6 == 0) {
                  if (uVar3 < uVar2) {
                    uVar6 = 0xffffffff;
                  }
                  else {
                    uVar6 = (uint)(uVar3 != uVar2);
                  }
                }
                if ((int)uVar6 < 0) {
                  puVar11 = (undefined8 *)puVar13[2];
                }
                else {
                  puVar11 = (undefined8 *)*puVar13;
                  puVar15 = puVar13;
                }
                puVar13 = puVar11;
              } while (*(char *)((longlong)puVar11 + 0x19) == '\0');
              puVar11 = local_f8;
              if (puVar15 == local_f8) goto LAB_180186f03;
              puVar11 = puVar15 + 4;
              uVar3 = puVar15[6];
              if (0xf < (ulonglong)puVar15[7]) {
                puVar11 = (undefined8 *)*puVar11;
              }
              if (0xf < uVar14) {
                puVar8 = (undefined8 *)*puVar8;
              }
              uVar14 = uVar3;
              if (uVar2 < uVar3) {
                uVar14 = uVar2;
              }
              if (uVar14 == 0) {
                uVar6 = 0;
              }
              else {
                uVar6 = memcmp(puVar8,puVar11,uVar14);
              }
              if (uVar6 == 0) {
                if (uVar2 < uVar3) {
                  uVar6 = 0xffffffff;
                }
                else {
                  uVar6 = (uint)(uVar2 != uVar3);
                }
              }
              puVar11 = local_f8;
              if ((int)uVar6 < 0) goto LAB_180186f03;
              local_d0 = puVar15;
              ppuVar7 = &local_d0;
            }
            else {
LAB_180186f03:
              local_108[0] = puVar11;
              ppuVar7 = local_108;
            }
            if (*ppuVar7 != puVar11) break;
            local_110 = local_110 + 1;
            local_e8 = local_e8 + 0x12;
          } while (local_110 < *(int *)(plVar12[4] + 0x78));
          puVar8 = (undefined8 *)plVar12[4];
          param_1 = local_d8;
          param_2 = local_e0;
        }
        if (local_110 == local_f0) {
          uVar9 = FUN_18016e4c0(&local_c0,"Import ",*puVar8);
          FUN_18001f730(local_a0,uVar9," but not used.");
          if (0xf < local_a8) {
            operator_delete((void *)CONCAT71(uStack_bf,local_c0));
          }
          local_a8 = 0xf;
          local_b0 = 0;
          local_c0 = 0;
          uVar9 = *(undefined8 *)plVar12[4];
          plVar4 = *(longlong **)(param_1 + 0x10);
          if (plVar4 == (longlong *)0x0) {
            local_128[0] = 0;
            uVar10 = FUN_180193b80(local_80,1,
                                   "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc"
                                   ,0xce6);
            uVar10 = FUN_180193cb0(uVar10,param_1 + 0x38);
            uVar10 = FUN_180193d70(uVar10,&DAT_18020cd84);
            uVar9 = FUN_180193cb0(uVar10,uVar9);
            uVar9 = FUN_180193d70(uVar9,&DAT_18022ff24);
            uVar9 = FUN_180193cb0(uVar9,local_a0);
            FUN_180193ca0(local_128,uVar9);
            FUN_180193c40(local_80);
          }
          else {
            local_130 = local_a0;
            local_138 = 9;
            (**(code **)(*plVar4 + 0x10))(plVar4,param_1 + 0x38,uVar9,param_2);
          }
          if (0xf < local_88) {
            operator_delete(local_a0[0]);
          }
          local_f8 = local_120;
          puVar11 = local_120;
        }
        if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
          plVar4 = (longlong *)plVar12[2];
          if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
            cVar1 = *(char *)(*plVar4 + 0x19);
            plVar12 = plVar4;
            plVar4 = (longlong *)*plVar4;
            while (cVar1 == '\0') {
              cVar1 = *(char *)(*plVar4 + 0x19);
              plVar12 = plVar4;
              plVar4 = (longlong *)*plVar4;
            }
          }
          else {
            cVar1 = *(char *)(plVar12[1] + 0x19);
            plVar5 = (longlong *)plVar12[1];
            plVar4 = plVar12;
            while ((plVar12 = plVar5, cVar1 == '\0' && (plVar4 == (longlong *)plVar12[2]))) {
              cVar1 = *(char *)(plVar12[1] + 0x19);
              plVar5 = (longlong *)plVar12[1];
              plVar4 = plVar12;
            }
          }
        }
      } while (plVar12 != *(longlong **)(param_1 + 0x78));
    }
    cVar1 = *(char *)((longlong)puVar11[1] + 0x19);
    plVar12 = (longlong *)puVar11[1];
    while (cVar1 == '\0') {
      FUN_180020080(&local_120,plVar12[2]);
      plVar4 = (longlong *)*plVar12;
      if (0xf < (ulonglong)plVar12[7]) {
        operator_delete((void *)plVar12[4]);
      }
      plVar12[7] = 0xf;
      plVar12[6] = 0;
      *(undefined1 *)(plVar12 + 4) = 0;
      operator_delete(plVar12);
      plVar12 = plVar4;
      puVar11 = local_120;
      cVar1 = *(char *)((longlong)plVar4 + 0x19);
    }
    puVar11[1] = puVar11;
    *local_120 = local_120;
    local_120[2] = local_120;
    local_118 = 0;
    operator_delete(local_120);
  }
  return;
}

