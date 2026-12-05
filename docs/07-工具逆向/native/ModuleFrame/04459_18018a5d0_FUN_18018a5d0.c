
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18018a5d0(undefined8 param_1,longlong param_2,undefined8 param_3)

{
  char cVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 **ppuVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  ulonglong uVar11;
  undefined8 *puVar12;
  uint uVar13;
  ulonglong uVar14;
  undefined1 auStack_178 [32];
  void **local_158;
  undefined1 local_148 [4];
  int local_144;
  undefined8 *local_140;
  undefined8 local_138;
  int *local_130;
  undefined8 *local_128;
  undefined8 *local_120;
  undefined8 *local_118;
  undefined8 *local_110;
  undefined8 local_108;
  undefined1 local_100;
  undefined7 uStack_ff;
  undefined8 local_f0;
  ulonglong local_e8;
  undefined1 local_e0;
  undefined7 uStack_df;
  undefined8 local_d0;
  ulonglong local_c8;
  undefined1 local_c0;
  undefined7 uStack_bf;
  undefined8 local_b0;
  ulonglong local_a8;
  void *local_a0 [3];
  ulonglong local_88;
  undefined1 local_80 [56];
  ulonglong local_48;
  
  local_108 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_178;
  uVar11 = 0;
  local_144 = 0;
  if (((*(byte *)(*(longlong *)(param_2 + 0x20) + 0x28) & 1) == 0) ||
     (*(char *)(*(longlong *)(param_2 + 0x20) + 0x48) == '\0')) {
    local_140 = (undefined8 *)0x0;
    local_138 = 0;
    puVar5 = (undefined8 *)FUN_18018c530(&local_140);
    uVar14 = uVar11;
    local_140 = puVar5;
    if (0 < *(int *)(param_2 + 0x2c)) {
      do {
        lVar2 = *(longlong *)(param_2 + 0x30);
        local_144 = *(int *)(lVar2 + 0x10 + uVar14);
        puVar10 = (undefined8 *)puVar5[1];
        puVar6 = puVar10;
        puVar12 = puVar5;
        if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
          do {
            if (*(int *)(puVar6 + 4) < local_144) {
              puVar7 = (undefined8 *)puVar6[2];
            }
            else {
              puVar7 = (undefined8 *)*puVar6;
              puVar12 = puVar6;
            }
            puVar6 = puVar7;
          } while (*(char *)((longlong)puVar7 + 0x19) == '\0');
          if ((puVar12 == puVar5) || (local_144 < *(int *)(puVar12 + 4))) goto LAB_18018a6af;
          local_118 = puVar12;
          ppuVar8 = &local_118;
        }
        else {
LAB_18018a6af:
          local_120 = puVar5;
          ppuVar8 = &local_120;
        }
        if (*ppuVar8 == puVar5) {
          puVar6 = *(undefined8 **)(lVar2 + 8 + uVar14);
          cVar1 = *(char *)((longlong)puVar10 + 0x19);
          puVar12 = puVar5;
          while (puVar7 = puVar10, cVar1 == '\0') {
            if (*(int *)(puVar7 + 4) < local_144) {
              puVar10 = (undefined8 *)puVar7[2];
              puVar7 = puVar12;
            }
            else {
              puVar10 = (undefined8 *)*puVar7;
            }
            cVar1 = *(char *)((longlong)puVar10 + 0x19);
            puVar12 = puVar7;
          }
          if ((puVar12 == puVar5) || (local_144 < *(int *)(puVar12 + 4))) {
            local_130 = &local_144;
            local_158 = (void **)FUN_1801707f0(&local_140,&DAT_1802b1583,&local_130,local_148);
            FUN_1801733c0(&local_140,&local_128,puVar12,local_158 + 4);
            puVar5 = local_140;
            puVar12 = local_128;
          }
          if (puVar12 + 5 != puVar6) {
            FUN_180006470(puVar12 + 5,puVar6,0,0xffffffffffffffff);
            puVar5 = local_140;
          }
        }
        else {
          uVar9 = FUN_18016e4c0(&local_e0,&DAT_18020ca24,*(undefined8 *)(lVar2 + 8 + uVar14));
          uVar9 = FUN_18001f730(&local_c0,uVar9,"\" uses the same enum value as \"");
          cVar1 = *(char *)((longlong)local_140[1] + 0x19);
          puVar5 = (undefined8 *)local_140[1];
          puVar10 = local_140;
          while (puVar6 = puVar5, cVar1 == '\0') {
            if (*(int *)(puVar6 + 4) < local_144) {
              puVar5 = (undefined8 *)puVar6[2];
              puVar6 = puVar10;
            }
            else {
              puVar5 = (undefined8 *)*puVar6;
            }
            cVar1 = *(char *)((longlong)puVar5 + 0x19);
            puVar10 = puVar6;
          }
          if ((puVar10 == local_140) || (local_144 < *(int *)(puVar10 + 4))) {
            local_130 = &local_144;
            local_158 = (void **)FUN_1801707f0(&local_140,&DAT_1802b1583,&local_130,local_148);
            FUN_1801733c0(&local_140,&local_110,puVar10,local_158 + 4);
            puVar10 = local_110;
          }
          uVar9 = FUN_18016e480(&local_100,uVar9,puVar10 + 5);
          FUN_18001f730(local_a0,uVar9,
                        "\". If this is intended, set \'option allow_alias = true;\' to the enum definition."
                       );
          if (0xf < local_e8) {
            operator_delete((void *)CONCAT71(uStack_ff,local_100));
          }
          local_e8 = 0xf;
          local_f0 = 0;
          local_100 = 0;
          if (0xf < local_a8) {
            operator_delete((void *)CONCAT71(uStack_bf,local_c0));
          }
          local_a8 = 0xf;
          local_b0 = 0;
          local_c0 = 0;
          if (0xf < local_c8) {
            operator_delete((void *)CONCAT71(uStack_df,local_e0));
          }
          local_c8 = 0xf;
          local_d0 = 0;
          local_e0 = 0;
          if (*(char *)(*(longlong *)(param_2 + 0x20) + 0x48) == '\0') {
            local_158 = local_a0;
            FUN_180176450(param_1,*(undefined8 *)(param_2 + 8),param_3,1);
          }
          else {
            local_148[0] = 0;
            uVar9 = FUN_180193b80(local_80,2,
                                  "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc"
                                  ,0x14f4);
            uVar9 = FUN_180193cb0(uVar9,local_a0);
            FUN_180193ca0(local_148,uVar9);
            FUN_180193c40(local_80);
          }
          puVar5 = local_140;
          if (0xf < local_88) {
            operator_delete(local_a0[0]);
            puVar5 = local_140;
          }
        }
        uVar13 = (int)uVar11 + 1;
        uVar11 = (ulonglong)uVar13;
        uVar14 = uVar14 + 0x28;
      } while ((int)uVar13 < *(int *)(param_2 + 0x2c));
    }
    cVar1 = *(char *)((longlong)puVar5[1] + 0x19);
    plVar4 = (longlong *)puVar5[1];
    while (cVar1 == '\0') {
      FUN_18018d400(&local_140,plVar4[2]);
      plVar3 = (longlong *)*plVar4;
      if (0xf < (ulonglong)plVar4[8]) {
        operator_delete((void *)plVar4[5]);
      }
      plVar4[8] = 0xf;
      plVar4[7] = 0;
      *(undefined1 *)(plVar4 + 5) = 0;
      operator_delete(plVar4);
      plVar4 = plVar3;
      puVar5 = local_140;
      cVar1 = *(char *)((longlong)plVar3 + 0x19);
    }
    puVar5[1] = puVar5;
    *local_140 = local_140;
    local_140[2] = local_140;
    local_138 = 0;
    operator_delete(local_140);
  }
  return;
}

