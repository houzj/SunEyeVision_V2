
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057bcb0(undefined8 param_1,longlong param_2,longlong param_3,undefined4 *param_4)

{
  char cVar1;
  int iVar2;
  undefined2 *puVar3;
  longlong lVar4;
  undefined8 uVar5;
  longlong lVar6;
  int iVar7;
  undefined1 auStack_278 [32];
  undefined8 uStack_258;
  int iStack_250;
  undefined8 uStack_248;
  undefined4 uStack_240;
  undefined4 auStack_238 [2];
  undefined8 uStack_230;
  undefined2 uStack_228;
  undefined6 uStack_226;
  undefined8 uStack_218;
  ulonglong uStack_210;
  int iStack_208;
  undefined4 uStack_204;
  ulonglong uStack_1f0;
  undefined1 auStack_1e8 [96];
  undefined1 uStack_188;
  undefined8 uStack_187;
  undefined8 uStack_17f;
  undefined8 uStack_177;
  undefined8 uStack_16f;
  undefined8 uStack_167;
  undefined8 uStack_15f;
  undefined8 uStack_157;
  undefined4 uStack_14f;
  undefined2 uStack_14b;
  undefined1 uStack_149;
  undefined1 uStack_148;
  undefined1 auStack_147 [271];
  ulonglong uStack_38;
  
  uStack_230 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_278;
  if ((param_2 != 0) && (param_3 != 0)) {
    iVar7 = 0;
    uStack_210 = 7;
    uStack_218 = 0;
    uStack_228 = 0;
    FUN_180582c10(&uStack_228,&UNK_1807c92c0,0);
    puVar3 = (undefined2 *)FUN_18057b460();
    if (&uStack_228 != puVar3) {
      if (7 < uStack_210) {
        __3_YAXPEAX_Z(CONCAT62(uStack_226,uStack_228));
      }
      uStack_210 = 7;
      uStack_218 = 0;
      uStack_228 = 0;
      FUN_180582320(&uStack_228,puVar3);
    }
    if (7 < uStack_1f0) {
      __3_YAXPEAX_Z(CONCAT44(uStack_204,iStack_208));
    }
    puVar3 = &uStack_228;
    if (7 < uStack_210) {
      puVar3 = (undefined2 *)CONCAT62(uStack_226,uStack_228);
    }
    iVar2 = _waccess(puVar3,0);
    if (iVar2 == -1) {
      if (7 < uStack_210) {
        __3_YAXPEAX_Z(CONCAT62(uStack_226,uStack_228));
      }
    }
    else {
      uStack_188 = 0;
      uStack_187 = 0;
      uStack_17f = 0;
      uStack_177 = 0;
      uStack_16f = 0;
      uStack_167 = 0;
      uStack_15f = 0;
      uStack_157 = 0;
      uStack_14f = 0;
      uStack_14b = 0;
      uStack_149 = 0;
      puVar3 = &uStack_228;
      if (7 < uStack_210) {
        puVar3 = (undefined2 *)CONCAT62(uStack_226,uStack_228);
      }
      lVar4 = func_0x000180736bd0(puVar3);
      lVar6 = lVar4;
      if (lVar4 == 0) {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar5 = FUN_18057a310();
          iStack_250 = 0;
          uStack_258 = CONCAT44(uStack_258._4_4_,0x3b9);
          FUN_18057a4b0(uVar5,4,&UNK_1807c93a8,&UNK_1807c9380);
        }
        auStack_238[0] = 0xe0000204;
        lVar6 = func_0x0001807464e2(auStack_238,&UNK_18084e2c8);
      }
      iVar2 = func_0x000180736a70(lVar6,&iStack_208);
      if (iVar2 == 0) {
        for (; iVar7 < iStack_208; iVar7 = iVar7 + 1) {
          uStack_148 = 0;
          func_0x000180746610(auStack_147,0,0x103);
          uStack_240 = 0;
          uStack_248 = 0;
          iStack_250 = 0;
          uStack_258 = 0;
          iVar2 = FUN_180736a20(lVar4,auStack_1e8,&uStack_148,0x104);
          if (iVar2 != 0) {
            cVar1 = FUN_18057a5b0(4);
            if (cVar1 != '\0') {
              uVar5 = FUN_18057a310();
              uStack_258 = CONCAT44(uStack_258._4_4_,0x3d0);
              iStack_250 = iVar2;
              FUN_18057a4b0(uVar5,4,&UNK_1807c9410,&UNK_1807c9380);
            }
code_r0x00018057bfd8:
            *param_4 = 0xffffffff;
            break;
          }
          iVar2 = FUN_180736f40(lVar4,param_3);
          if ((iVar2 != 0) || (iVar2 = FUN_180737390(lVar4,&uStack_188,0x40), iVar2 < 0))
          goto code_r0x00018057bfd8;
          *param_4 = 1;
          FUN_180736960(lVar4);
          FUN_180736b10(lVar4);
        }
      }
      else {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar5 = FUN_18057a310();
          iStack_250 = 0;
          uStack_258 = CONCAT44(uStack_258._4_4_,0x3c3);
          FUN_18057a4b0(uVar5,4,&UNK_1807c93d8,&UNK_1807c9380);
        }
      }
      FUN_180736910(lVar4);
      if (7 < uStack_210) {
        __3_YAXPEAX_Z(CONCAT62(uStack_226,uStack_228));
      }
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_278);
  return;
}

