
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057b930(undefined8 param_1,longlong param_2,int *param_3)

{
  int iVar1;
  undefined2 *puVar2;
  longlong lVar3;
  longlong lVar4;
  int iVar5;
  undefined1 auStack_288 [32];
  undefined8 uStack_268;
  undefined4 uStack_260;
  undefined8 uStack_258;
  undefined4 uStack_250;
  int iStack_248;
  undefined4 uStack_244;
  undefined4 uStack_240;
  undefined4 uStack_23c;
  undefined4 auStack_238 [2];
  longlong lStack_230;
  undefined8 uStack_228;
  undefined2 uStack_220;
  undefined6 uStack_21e;
  undefined8 uStack_210;
  ulonglong uStack_208;
  int iStack_200;
  undefined4 uStack_1fc;
  ulonglong uStack_1e8;
  undefined1 auStack_1d8 [96];
  undefined1 uStack_178;
  undefined8 uStack_177;
  undefined8 uStack_16f;
  undefined8 uStack_167;
  undefined8 uStack_15f;
  undefined8 uStack_157;
  undefined8 uStack_14f;
  undefined8 uStack_147;
  undefined4 uStack_13f;
  undefined2 uStack_13b;
  undefined1 uStack_139;
  undefined1 uStack_138;
  undefined1 auStack_137 [271];
  ulonglong uStack_28;
  
  uStack_228 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_288;
  if (param_2 != 0) {
    uStack_208 = 7;
    iVar5 = 0;
    uStack_210 = 0;
    uStack_220 = 0;
    FUN_180582c10(&uStack_220,&UNK_1807c92c0,0);
    puVar2 = (undefined2 *)FUN_18057b460();
    if (&uStack_220 != puVar2) {
      if (7 < uStack_208) {
        __3_YAXPEAX_Z(CONCAT62(uStack_21e,uStack_220));
      }
      uStack_208 = 7;
      uStack_210 = 0;
      uStack_220 = 0;
      FUN_180582320(&uStack_220,puVar2);
    }
    if (7 < uStack_1e8) {
      __3_YAXPEAX_Z(CONCAT44(uStack_1fc,iStack_200));
    }
    puVar2 = &uStack_220;
    if (7 < uStack_208) {
      puVar2 = (undefined2 *)CONCAT62(uStack_21e,uStack_220);
    }
    iVar1 = _waccess(puVar2,0);
    if (iVar1 == -1) {
      if (7 < uStack_208) {
        __3_YAXPEAX_Z(CONCAT62(uStack_21e,uStack_220));
      }
    }
    else {
      iStack_248 = 0;
      uStack_178 = 0;
      uStack_177 = 0;
      uStack_16f = 0;
      uStack_167 = 0;
      uStack_15f = 0;
      uStack_157 = 0;
      uStack_14f = 0;
      uStack_147 = 0;
      uStack_13f = 0;
      uStack_13b = 0;
      uStack_139 = 0;
      puVar2 = &uStack_220;
      if (7 < uStack_208) {
        puVar2 = (undefined2 *)CONCAT62(uStack_21e,uStack_220);
      }
      lVar3 = func_0x000180736bd0(puVar2);
      lVar4 = lVar3;
      lStack_230 = lVar3;
      if (lVar3 == 0) {
        iStack_248 = -0x1ffffdfc;
        uStack_23c = 0xe0000204;
        lVar4 = func_0x0001807464e2(&uStack_23c,&UNK_18084e2c8);
      }
      iVar1 = func_0x000180736a70(lVar4,&iStack_200);
      if (iVar1 != 0) {
        iStack_248 = -0x1ffffdfc;
        uStack_244 = 0xe0000204;
        func_0x0001807464e2(&uStack_244,&UNK_18084e2c8);
      }
      for (; iVar5 < iStack_200; iVar5 = iVar5 + 1) {
        uStack_138 = 0;
        func_0x000180746610(auStack_137,0,0x103);
        uStack_250 = 0;
        uStack_258 = 0;
        uStack_260 = 0;
        uStack_268 = 0;
        iVar1 = FUN_180736a20(lVar3,auStack_1d8,&uStack_138,0x104);
        if (iVar1 != 0) {
          iStack_248 = -0x1ffffdfc;
          uStack_240 = 0xe0000204;
          func_0x0001807464e2(&uStack_240,&UNK_18084e2c8);
        }
        iStack_248 = FUN_180736f40(lVar3,0);
        if (iStack_248 != 0) {
          iStack_248 = -0x1ffffdff;
          auStack_238[0] = 0xe0000201;
          func_0x0001807464e2(auStack_238,&UNK_18084e2c8);
        }
        iVar1 = FUN_180737390(lVar3,&uStack_178,0x40);
        while (iVar1 < 0) {
          if (iVar1 == -3) {
            *param_3 = 1;
            goto code_r0x00018057bc2c;
          }
          iVar1 = FUN_180737390(lVar3,&uStack_178,0x40);
        }
        *param_3 = 0;
code_r0x00018057bc2c:
        if (*param_3 == 1) break;
        FUN_180736960(lVar3);
        FUN_180736b10(lVar3);
      }
      FUN_180736910(lVar3);
      if (7 < uStack_208) {
        __3_YAXPEAX_Z(CONCAT62(uStack_21e,uStack_220));
      }
    }
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_288);
  return;
}

