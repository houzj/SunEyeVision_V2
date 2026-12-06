
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d0560(longlong param_1,undefined8 param_2,longlong *param_3,undefined8 *param_4)

{
  ulonglong uVar1;
  bool bVar2;
  undefined4 uVar3;
  ulonglong uVar4;
  char cVar5;
  uint uVar6;
  uint uVar7;
  undefined8 uVar8;
  longlong lVar9;
  undefined1 *puVar10;
  undefined8 uVar11;
  undefined1 *puVar12;
  void *_Buf1;
  size_t sVar13;
  ulonglong _Size;
  undefined1 auStack_2c8 [32];
  undefined4 local_2a8;
  undefined4 uStack_2a4;
  undefined1 local_2a0 [8];
  undefined8 local_298;
  undefined8 local_290;
  undefined1 local_288;
  undefined7 uStack_287;
  ulonglong local_278;
  ulonglong local_270;
  undefined1 local_268;
  undefined7 uStack_267;
  ulonglong local_258;
  ulonglong local_250;
  undefined1 local_248;
  undefined7 uStack_247;
  undefined8 local_238;
  ulonglong local_230;
  undefined1 local_228;
  undefined7 uStack_227;
  undefined8 local_218;
  ulonglong local_210;
  undefined1 local_208;
  undefined7 uStack_207;
  undefined8 local_1f8;
  ulonglong local_1f0;
  undefined1 local_1e8;
  undefined7 uStack_1e7;
  undefined8 local_1d8;
  ulonglong local_1d0;
  undefined1 local_1c8;
  undefined7 uStack_1c7;
  undefined8 local_1b8;
  ulonglong local_1b0;
  undefined1 local_1a8;
  undefined7 uStack_1a7;
  undefined8 local_198;
  ulonglong local_190;
  undefined1 local_188;
  undefined7 uStack_187;
  undefined8 local_178;
  ulonglong local_170;
  undefined1 local_168;
  undefined7 uStack_167;
  undefined8 local_158;
  ulonglong local_150;
  undefined1 local_148;
  undefined7 uStack_147;
  undefined8 local_138;
  ulonglong local_130;
  undefined1 local_128;
  undefined7 uStack_127;
  undefined8 local_118;
  ulonglong local_110;
  undefined1 local_108;
  undefined7 uStack_107;
  undefined8 local_f8;
  ulonglong local_f0;
  undefined1 local_e8;
  undefined7 uStack_e7;
  undefined8 local_d8;
  ulonglong local_d0;
  undefined1 local_c8;
  undefined7 uStack_c7;
  undefined8 local_b8;
  ulonglong local_b0;
  undefined1 local_a8;
  undefined7 uStack_a7;
  undefined8 local_98;
  ulonglong local_90;
  undefined1 local_88 [56];
  ulonglong local_50;
  
  local_290 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_2c8;
  uVar7 = 0;
  local_2a8 = 0;
  switch(*(undefined4 *)(&DAT_18020a030 + (longlong)*(int *)((longlong)param_4 + 0x3c) * 4)) {
  case 1:
    cVar5 = FUN_1801d1800(param_1,&local_2a8,0x7fffffff);
    if (cVar5 == '\0') {
      return 0;
    }
    if (*(int *)(param_4 + 8) == 3) {
      (**(code **)(*param_3 + 0x200))();
      return 1;
    }
    (**(code **)(*param_3 + 0xe0))(param_3,param_2,param_4,local_2a8);
    return 1;
  case 2:
    cVar5 = FUN_1801d1800(param_1,&local_2a8,0x7fffffffffffffff);
    if (cVar5 == '\0') {
      return 0;
    }
    if (*(int *)(param_4 + 8) == 3) {
      (**(code **)(*param_3 + 0x208))();
    }
    else {
      (**(code **)(*param_3 + 0xe8))(param_3,param_2,param_4,CONCAT44(uStack_2a4,local_2a8));
    }
    break;
  case 3:
    cVar5 = FUN_1801d1c40(param_1,&local_2a8,0xffffffff);
    if (cVar5 == '\0') {
      return 0;
    }
    if (*(int *)(param_4 + 8) == 3) {
      (**(code **)(*param_3 + 0x210))();
    }
    else {
      (**(code **)(*param_3 + 0xf0))(param_3,param_2,param_4,local_2a8);
    }
    break;
  case 4:
    cVar5 = FUN_1801d1c40(param_1,&local_2a8,0xffffffffffffffff);
    if (cVar5 == '\0') {
      return 0;
    }
    if (*(int *)(param_4 + 8) == 3) {
      (**(code **)(*param_3 + 0x218))();
    }
    else {
      (**(code **)(*param_3 + 0xf8))(param_3,param_2,param_4,CONCAT44(uStack_2a4,local_2a8));
    }
    break;
  case 5:
    cVar5 = FUN_1801cef40(param_1,&local_2a8);
    if (cVar5 == '\0') {
      return 0;
    }
    if (*(int *)(param_4 + 8) == 3) {
      (**(code **)(*param_3 + 0x228))();
    }
    else {
      (**(code **)(*param_3 + 0x108))(param_3,param_2,param_4,CONCAT44(uStack_2a4,local_2a8));
    }
    break;
  case 6:
    cVar5 = FUN_1801cef40(param_1,&local_2a8);
    if (cVar5 == '\0') {
      return 0;
    }
    lVar9 = *param_3;
    if (*(int *)(param_4 + 8) == 3) {
      uVar11 = FUN_1801d68e0(CONCAT44(uStack_2a4,local_2a8));
      (**(code **)(lVar9 + 0x220))(param_3,param_2,param_4,uVar11);
    }
    else {
      uVar11 = FUN_1801d68e0(CONCAT44(uStack_2a4,local_2a8));
      (**(code **)(lVar9 + 0x100))(param_3,param_2,param_4,uVar11);
    }
    break;
  case 7:
    if (*(int *)(param_1 + 0x28) == 3) {
      cVar5 = FUN_1801d1c40(param_1,&local_2a8,1);
      if (cVar5 == '\0') {
        return 0;
      }
      if (*(int *)(param_4 + 8) == 3) {
        (**(code **)(*param_3 + 0x230))();
        return 1;
      }
      (**(code **)(*param_3 + 0x110))(param_3,param_2,param_4,CONCAT44(uStack_2a4,local_2a8) != 0);
      return 1;
    }
    local_270 = 0xf;
    local_278 = 0;
    local_288 = 0;
    cVar5 = FUN_1801d1350(param_1,&local_288);
    uVar4 = local_278;
    if (cVar5 == '\0') {
LAB_1801d07fb:
      if (0xf < local_270) {
        operator_delete((void *)CONCAT71(uStack_287,local_288));
      }
      return 0;
    }
    puVar10 = (undefined1 *)CONCAT71(uStack_287,local_288);
    puVar12 = &local_288;
    if (0xf < local_270) {
      puVar12 = puVar10;
    }
    sVar13 = 4;
    if (local_278 < 4) {
      sVar13 = local_278;
    }
    if (sVar13 != 0) {
      uVar7 = memcmp(puVar12,&DAT_18021cf30,sVar13);
      puVar10 = (undefined1 *)CONCAT71(uStack_287,local_288);
    }
    if (uVar7 == 0) {
      if (uVar4 < 4) {
        uVar7 = 0xffffffff;
      }
      else {
        uVar7 = (uint)(uVar4 != 4);
      }
    }
    if (uVar7 == 0) {
LAB_1801d0bf3:
      uVar11 = 1;
    }
    else {
      puVar12 = &local_288;
      if (0xf < local_270) {
        puVar12 = puVar10;
      }
      sVar13 = 4;
      if (uVar4 < 4) {
        sVar13 = uVar4;
      }
      uVar6 = 0;
      uVar7 = uVar6;
      if (sVar13 != 0) {
        uVar7 = memcmp(puVar12,&DAT_1802179b0,sVar13);
        puVar10 = (undefined1 *)CONCAT71(uStack_287,local_288);
      }
      if (uVar7 == 0) {
        if (uVar4 < 4) {
          uVar7 = 0xffffffff;
        }
        else {
          uVar7 = (uint)(uVar4 != 4);
        }
      }
      if (uVar7 == 0) goto LAB_1801d0bf3;
      puVar12 = &local_288;
      if (0xf < local_270) {
        puVar12 = puVar10;
      }
      if ((ulonglong)(uVar4 != 0) != 0) {
        uVar6 = memcmp(puVar12,&DAT_180212970,(ulonglong)(uVar4 != 0));
        puVar10 = (undefined1 *)CONCAT71(uStack_287,local_288);
      }
      if (uVar6 == 0) {
        if (uVar4 == 0) {
          uVar6 = 0xffffffff;
        }
        else {
          uVar6 = (uint)(uVar4 != 1);
        }
      }
      if (uVar6 == 0) goto LAB_1801d0bf3;
      puVar12 = &local_288;
      if (0xf < local_270) {
        puVar12 = puVar10;
      }
      sVar13 = 5;
      if (uVar4 < 5) {
        sVar13 = uVar4;
      }
      if (sVar13 == 0) {
        uVar7 = 0;
      }
      else {
        uVar7 = memcmp(puVar12,"false",sVar13);
        puVar10 = (undefined1 *)CONCAT71(uStack_287,local_288);
      }
      if (uVar7 == 0) {
        if (uVar4 < 5) {
          uVar7 = 0xffffffff;
        }
        else {
          uVar7 = (uint)(uVar4 != 5);
        }
      }
      if (uVar7 != 0) {
        puVar12 = &local_288;
        if (0xf < local_270) {
          puVar12 = puVar10;
        }
        sVar13 = 5;
        if (uVar4 < 5) {
          sVar13 = uVar4;
        }
        if (sVar13 == 0) {
          uVar7 = 0;
        }
        else {
          uVar7 = memcmp(puVar12,"False",sVar13);
          puVar10 = (undefined1 *)CONCAT71(uStack_287,local_288);
        }
        uVar11 = 0;
        uVar6 = 0;
        if (uVar7 == 0) {
          if (uVar4 < 5) {
            uVar7 = 0xffffffff;
          }
          else {
            uVar7 = (uint)(uVar4 != 5);
          }
        }
        if (uVar7 != 0) {
          puVar12 = &local_288;
          if (0xf < local_270) {
            puVar12 = puVar10;
          }
          if ((ulonglong)(uVar4 != 0) != 0) {
            uVar6 = memcmp(puVar12,&DAT_180212974,(ulonglong)(uVar4 != 0));
          }
          if (uVar6 == 0) {
            if (uVar4 == 0) {
              uVar6 = 0xffffffff;
            }
            else {
              uVar6 = (uint)(uVar4 != 1);
            }
          }
          if (uVar6 != 0) {
            uVar8 = FUN_18016e4c0(&local_128,"Invalid value for boolean field \"",*param_4);
            uVar8 = FUN_18001f730(&local_1e8,uVar8,"\". Value: \"");
            uVar8 = FUN_18016e480(&local_e8,uVar8,&local_288);
            uVar8 = FUN_18001f730(&local_1a8,uVar8,&DAT_18020ce60);
            FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),
                          uVar8);
            if (0xf < local_190) {
              operator_delete((void *)CONCAT71(uStack_1a7,local_1a8));
            }
            local_190 = 0xf;
            local_1a8 = 0;
            local_198 = uVar11;
            if (0xf < local_d0) {
              operator_delete((void *)CONCAT71(uStack_e7,local_e8));
            }
            local_d0 = 0xf;
            local_e8 = 0;
            local_d8 = uVar11;
            if (0xf < local_1d0) {
              operator_delete((void *)CONCAT71(uStack_1e7,local_1e8));
            }
            local_1d0 = 0xf;
            local_1e8 = 0;
            local_1d8 = uVar11;
            if (0xf < local_110) {
              operator_delete((void *)CONCAT71(uStack_127,local_128));
            }
            local_110 = 0xf;
            local_128 = 0;
            local_118 = uVar11;
            goto LAB_1801d07fb;
          }
        }
      }
      uVar11 = 0;
    }
    if (*(int *)(param_4 + 8) == 3) {
      (**(code **)(*param_3 + 0x230))();
    }
    else {
      (**(code **)(*param_3 + 0x110))(param_3,param_2,param_4,uVar11);
    }
    goto LAB_1801d07e0;
  case 8:
    local_270 = 0xf;
    local_278 = 0;
    local_288 = 0;
    uVar11 = param_4[0xe];
    local_298 = uVar11;
    if (*(int *)(param_1 + 0x28) == 2) {
      cVar5 = FUN_1801d1350(param_1,&local_288);
      if (cVar5 != '\0') {
        lVar9 = FUN_180183eb0(uVar11,&local_288);
LAB_1801d0ddb:
        if (lVar9 != 0) {
          if (*(int *)(param_4 + 8) == 3) {
            (**(code **)(*param_3 + 0x240))();
          }
          else {
            (**(code **)(*param_3 + 0x120))(param_3,param_2,param_4,lVar9);
          }
          goto LAB_1801d07e0;
        }
        if (*(char *)(param_1 + 0xf6) != '\0') {
          uVar11 = FUN_18016e4c0(&local_108,"Unknown enumeration value of \"",&local_288);
          uVar11 = FUN_18001f730(&local_148,uVar11,"\" for field \"");
          uVar11 = FUN_18016e480(&local_188,uVar11,*param_4);
          uVar11 = FUN_18001f730(&local_1c8,uVar11,&DAT_18020ce60);
          FUN_1801d47d0(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),
                        uVar11);
          if (0xf < local_1b0) {
            operator_delete((void *)CONCAT71(uStack_1c7,local_1c8));
          }
          local_1b0 = 0xf;
          local_1b8 = 0;
          local_1c8 = 0;
          if (0xf < local_170) {
            operator_delete((void *)CONCAT71(uStack_187,local_188));
          }
          local_170 = 0xf;
          local_178 = 0;
          local_188 = 0;
          if (0xf < local_130) {
            operator_delete((void *)CONCAT71(uStack_147,local_148));
          }
          local_130 = 0xf;
          local_138 = 0;
          local_148 = 0;
          if (0xf < local_f0) {
            operator_delete((void *)CONCAT71(uStack_107,local_108));
          }
          local_f0 = 0xf;
          local_f8 = 0;
          local_108 = 0;
          uVar11 = 1;
          goto LAB_1801d1071;
        }
        uVar11 = FUN_18016e4c0(&local_208,"Unknown enumeration value of \"",&local_288);
        uVar11 = FUN_18001f730(&local_228,uVar11,"\" for field \"");
        uVar11 = FUN_18016e480(&local_168,uVar11,*param_4);
        uVar11 = FUN_18001f730(&local_a8,uVar11,&DAT_18020ce60);
        FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar11
                     );
        if (0xf < local_90) {
          operator_delete((void *)CONCAT71(uStack_a7,local_a8));
        }
        local_90 = 0xf;
        local_98 = 0;
        local_a8 = 0;
        if (0xf < local_150) {
          operator_delete((void *)CONCAT71(uStack_167,local_168));
        }
        local_150 = 0xf;
        local_158 = 0;
        local_168 = 0;
        if (0xf < local_210) {
          operator_delete((void *)CONCAT71(uStack_227,local_228));
        }
        local_210 = 0xf;
        local_218 = 0;
        local_228 = 0;
        if (0xf < local_1f0) {
          operator_delete((void *)CONCAT71(uStack_207,local_208));
        }
        local_1f0 = 0xf;
        local_1f8 = 0;
        local_208 = 0;
      }
    }
    else {
      local_250 = 0xf;
      local_258 = 0;
      local_268 = 0;
      FUN_180006300(&local_268,&DAT_180204bc0,1);
      uVar4 = local_258;
      puVar10 = (undefined1 *)CONCAT71(uStack_267,local_268);
      puVar12 = &local_268;
      if (0xf < local_250) {
        puVar12 = puVar10;
      }
      uVar1 = *(ulonglong *)(param_1 + 0x40);
      if (*(ulonglong *)(param_1 + 0x48) < 0x10) {
        _Buf1 = (void *)(param_1 + 0x30);
      }
      else {
        _Buf1 = *(void **)(param_1 + 0x30);
      }
      _Size = local_258;
      if (uVar1 < local_258) {
        _Size = uVar1;
      }
      if (_Size == 0) {
        uVar7 = 0;
      }
      else {
        uVar7 = memcmp(_Buf1,puVar12,_Size);
        puVar10 = (undefined1 *)CONCAT71(uStack_267,local_268);
      }
      if (uVar7 == 0) {
        if (uVar1 < uVar4) {
          uVar7 = 0xffffffff;
        }
        else {
          uVar7 = (uint)(uVar1 != uVar4);
        }
      }
      if ((uVar7 == 0) || (*(int *)(param_1 + 0x28) == 3)) {
        bVar2 = true;
      }
      else {
        bVar2 = false;
      }
      if (0xf < local_250) {
        operator_delete(puVar10);
      }
      local_250 = 0xf;
      local_258 = 0;
      local_268 = 0;
      if (bVar2) {
        cVar5 = FUN_1801d1800(param_1,&local_2a8,0x7fffffff);
        uVar3 = local_2a8;
        if (cVar5 != '\0') {
          puVar10 = (undefined1 *)FUN_1801afd60(&local_248,CONCAT44(uStack_2a4,local_2a8));
          if (&local_288 != puVar10) {
            if (0xf < local_270) {
              operator_delete((void *)CONCAT71(uStack_287,local_288));
            }
            local_270 = 0xf;
            local_278 = 0;
            local_288 = 0;
            FUN_18001f540(&local_288,puVar10);
          }
          if (0xf < local_230) {
            operator_delete((void *)CONCAT71(uStack_247,local_248));
          }
          local_230 = 0xf;
          local_238 = 0;
          local_248 = 0;
          lVar9 = FUN_180183f40(local_298,uVar3);
          goto LAB_1801d0ddb;
        }
      }
      else {
        uVar11 = FUN_18016e4c0(&local_c8,"Expected integer or identifier, got: ",param_1 + 0x30);
        FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar11
                     );
        if (0xf < local_b0) {
          operator_delete((void *)CONCAT71(uStack_c7,local_c8));
        }
        local_b0 = 0xf;
        local_b8 = 0;
        local_c8 = 0;
      }
    }
    uVar11 = 0;
LAB_1801d1071:
    if (0xf < local_270) {
      operator_delete((void *)CONCAT71(uStack_287,local_288));
      return uVar11;
    }
    return uVar11;
  case 9:
    local_270 = 0xf;
    local_278 = 0;
    local_288 = 0;
    cVar5 = FUN_1801d1970(param_1,&local_288);
    if (cVar5 == '\0') goto LAB_1801d07fb;
    if (*(int *)(param_4 + 8) == 3) {
      (**(code **)(*param_3 + 0x238))();
    }
    else {
      (**(code **)(*param_3 + 0x118))(param_3,param_2,param_4,&local_288);
    }
LAB_1801d07e0:
    if (0xf < local_270) {
      operator_delete((void *)CONCAT71(uStack_287,local_288));
    }
    break;
  case 10:
    local_2a0[0] = 0;
    uVar11 = FUN_180193b80(local_88,3,
                           "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\text_format.cc",
                           0x2eb);
    uVar11 = FUN_180193d70(uVar11,"Reached an unintended state: CPPTYPE_MESSAGE");
    FUN_180193ca0(local_2a0,uVar11);
    FUN_180193c40(local_88);
  }
  return 1;
}

