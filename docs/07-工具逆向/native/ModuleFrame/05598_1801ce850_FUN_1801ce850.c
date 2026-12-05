
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801ce850(longlong param_1,undefined8 param_2,undefined8 *param_3)

{
  longlong lVar1;
  char cVar2;
  uint uVar3;
  uint uVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  ulonglong _Size;
  undefined1 auStack_158 [32];
  undefined8 local_138;
  undefined1 local_130;
  undefined7 uStack_12f;
  undefined8 local_120;
  ulonglong local_118;
  undefined1 local_110;
  undefined7 uStack_10f;
  undefined8 local_100;
  ulonglong local_f8;
  undefined1 local_f0;
  undefined7 uStack_ef;
  undefined8 local_e0;
  ulonglong local_d8;
  undefined1 local_d0;
  undefined7 uStack_cf;
  undefined8 local_c0;
  ulonglong local_b8;
  undefined1 local_b0;
  undefined7 uStack_af;
  undefined8 local_a0;
  ulonglong local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  undefined8 local_60;
  ulonglong local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  ulonglong uVar9;
  
  local_138 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_158;
  local_98 = 0xf;
  uVar8 = 0;
  local_a0 = 0;
  local_b0 = 0;
  local_d8 = 0xf;
  local_e0 = 0;
  local_f0 = 0;
  local_b8 = 0xf;
  local_c0 = 0;
  local_d0 = 0;
  cVar2 = FUN_1801d1350(param_1,&local_b0);
  if (cVar2 != '\0') {
    local_118 = 0xf;
    local_120 = 0;
    local_130 = 0;
    FUN_180006300(&local_130,&DAT_18021dc78,1);
    cVar2 = FUN_1801ce6e0(param_1,&local_130);
    if (0xf < local_118) {
      operator_delete((void *)CONCAT71(uStack_12f,local_130));
    }
    if ((cVar2 != '\0') && (cVar2 = FUN_1801d1350(param_1,&local_f0), cVar2 != '\0')) {
      local_118 = 0xf;
      local_120 = 0;
      local_130 = 0;
      FUN_180006300(&local_130,&DAT_18021dc78,1);
      cVar2 = FUN_1801ce6e0(param_1,&local_130);
      if (0xf < local_118) {
        operator_delete((void *)CONCAT71(uStack_12f,local_130));
      }
      if ((cVar2 != '\0') && (cVar2 = FUN_1801d1350(param_1,&local_d0), cVar2 != '\0')) {
        local_118 = 0xf;
        local_120 = 0;
        local_130 = 0;
        FUN_180006300(&local_130,&DAT_1802387a4,1);
        cVar2 = FUN_1801ce6e0(param_1,&local_130);
        if (0xf < local_118) {
          operator_delete((void *)CONCAT71(uStack_12f,local_130));
        }
        if ((cVar2 != '\0') && (cVar2 = FUN_1801d1130(param_1,param_2), cVar2 != '\0')) {
          uVar5 = FUN_180108270(local_50,&local_b0,&DAT_18021dc78);
          uVar5 = FUN_18016e480(&local_110,uVar5,&local_f0);
          uVar5 = FUN_18001f730(&local_70,uVar5,&DAT_18021dc78);
          uVar5 = FUN_18016e480(&local_90,uVar5,&local_d0);
          uVar5 = FUN_18001f730(&local_130,uVar5,&DAT_1802387a4);
          FUN_180079060(param_3,uVar5);
          if (0xf < local_118) {
            operator_delete((void *)CONCAT71(uStack_12f,local_130));
          }
          local_118 = 0xf;
          local_120 = 0;
          local_130 = 0;
          if (0xf < local_78) {
            operator_delete((void *)CONCAT71(uStack_8f,local_90));
          }
          local_78 = 0xf;
          local_80 = 0;
          local_90 = 0;
          if (0xf < local_58) {
            operator_delete((void *)CONCAT71(uStack_6f,local_70));
          }
          local_58 = 0xf;
          local_60 = 0;
          local_70 = 0;
          if (0xf < local_f8) {
            operator_delete((void *)CONCAT71(uStack_10f,local_110));
          }
          local_f8 = 0xf;
          local_100 = 0;
          local_110 = 0;
          if (0xf < local_38) {
            operator_delete(local_50[0]);
          }
          uVar9 = uVar8;
          if (s_type_googleapis_com__180219f68[0] != '\0') {
            uVar7 = 0xffffffffffffffff;
            do {
              lVar1 = uVar7 + 1;
              uVar9 = uVar7 + 1;
              uVar7 = uVar7 + 1;
            } while ("type.googleapis.com/"[lVar1] != '\0');
          }
          uVar7 = param_3[2];
          puVar6 = param_3;
          if (0xf < (ulonglong)param_3[3]) {
            puVar6 = (undefined8 *)*param_3;
          }
          _Size = uVar9;
          if (uVar7 < uVar9) {
            _Size = uVar7;
          }
          uVar4 = 0;
          uVar3 = uVar4;
          if (_Size != 0) {
            uVar3 = memcmp(puVar6,"type.googleapis.com/",_Size);
          }
          if (uVar3 == 0) {
            if (uVar7 < uVar9) {
              uVar3 = 0xffffffff;
            }
            else {
              uVar3 = (uint)(uVar7 != uVar9);
            }
          }
          if (uVar3 != 0) {
            if (s_type_googleprod_com__180219f80[0] != '\0') {
              uVar9 = 0xffffffffffffffff;
              do {
                uVar8 = uVar9 + 1;
                lVar1 = uVar9 + 1;
                uVar9 = uVar8;
              } while ("type.googleprod.com/"[lVar1] != '\0');
            }
            puVar6 = param_3;
            if (0xf < (ulonglong)param_3[3]) {
              puVar6 = (undefined8 *)*param_3;
            }
            uVar9 = uVar8;
            if (uVar7 < uVar8) {
              uVar9 = uVar7;
            }
            if (uVar9 != 0) {
              uVar4 = memcmp(puVar6,"type.googleprod.com/",uVar9);
            }
            if (uVar4 == 0) {
              if (uVar7 < uVar8) {
                uVar4 = 0xffffffff;
              }
              else {
                uVar4 = (uint)(uVar7 != uVar8);
              }
            }
            if (uVar4 != 0) {
              uVar5 = FUN_18016e4c0(local_50,
                                    "TextFormat::Parser for Any supports only type.googleapis.com and type.googleprod.com, but found \""
                                    ,param_3);
              uVar5 = FUN_18001f730(&local_110,uVar5,&DAT_18020ca24);
              FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),
                            uVar5);
              if (0xf < local_f8) {
                operator_delete((void *)CONCAT71(uStack_10f,local_110));
              }
              local_f8 = 0xf;
              local_100 = 0;
              local_110 = 0;
              if (0xf < local_38) {
                operator_delete(local_50[0]);
              }
              goto LAB_1801cec66;
            }
          }
          uVar5 = 1;
          goto LAB_1801cec68;
        }
      }
    }
  }
LAB_1801cec66:
  uVar5 = 0;
LAB_1801cec68:
  if (0xf < local_b8) {
    operator_delete((void *)CONCAT71(uStack_cf,local_d0));
  }
  local_b8 = 0xf;
  local_c0 = 0;
  local_d0 = 0;
  if (0xf < local_d8) {
    operator_delete((void *)CONCAT71(uStack_ef,local_f0));
  }
  local_d8 = 0xf;
  local_e0 = 0;
  local_f0 = 0;
  if (0xf < local_98) {
    operator_delete((void *)CONCAT71(uStack_af,local_b0));
  }
  return uVar5;
}

