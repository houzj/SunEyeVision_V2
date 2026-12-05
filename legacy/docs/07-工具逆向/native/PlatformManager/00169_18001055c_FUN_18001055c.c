
ulonglong FUN_18001055c(undefined8 param_1,int param_2,undefined4 *param_3)

{
  int iVar1;
  uint uVar2;
  ulonglong uVar3;
  undefined4 *puVar4;
  longlong lVar5;
  int aiStackX_10 [2];
  undefined1 auStack_38 [32];
  
  *param_3 = 0;
  if (param_2 - 1U < 0x100) {
    puVar4 = (undefined4 *)&UNK_180777d60;
    do {
      iVar1 = func_0x00018000dc08(param_1,*puVar4);
      if (iVar1 == 0) {
        *param_3 = 1;
        goto code_r0x000180010639;
      }
      puVar4 = puVar4 + 1;
    } while ((longlong)puVar4 < 0x180778160);
    uVar3 = FUN_1800104f8(param_1,aiStackX_10);
    if ((int)uVar3 == 0) {
      if (aiStackX_10[0] == 1) {
code_r0x000180010639:
        uVar3 = 0;
      }
      else {
        uVar3 = FUN_18000f16c(auStack_38);
        if ((int)uVar3 == 0) {
          lVar5 = 0;
          uVar3 = uVar3 & 0xffffffff;
          if (0 < (longlong)param_2) {
            do {
              FUN_180010e6c(auStack_38,*(undefined4 *)(&UNK_180777d60 + lVar5 * 4));
              uVar2 = FUN_18001065c(param_1,auStack_38,aiStackX_10);
              uVar3 = (ulonglong)uVar2;
              if ((uVar2 != 0) || (aiStackX_10[0] == 0)) goto code_r0x000180010625;
              lVar5 = lVar5 + 1;
            } while (lVar5 < param_2);
          }
          *param_3 = 1;
code_r0x000180010625:
          FUN_18000db54(auStack_38);
        }
      }
    }
  }
  else {
    uVar3 = 0xfffffffd;
  }
  return uVar3;
}

