
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807004b0(char *param_1,char *param_2,undefined8 *param_3)

{
  char cVar1;
  char *pcVar2;
  longlong lVar3;
  undefined8 uVar4;
  char *pcVar5;
  char *pcVar6;
  longlong lVar7;
  undefined1 auStack_78 [32];
  undefined8 uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  undefined8 uStack_40;
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  cVar1 = *param_2;
  if (cVar1 != '\0') {
    if (param_2[1] == '\0') {
      pcVar5 = param_1;
      if (0xf < *(ulonglong *)(param_1 + 0x18)) {
        pcVar5 = *(char **)param_1;
      }
      lVar7 = *(longlong *)(param_1 + 0x10);
      pcVar2 = pcVar5;
      while (pcVar2 != pcVar5 + lVar7) {
        pcVar6 = pcVar2;
        if (*pcVar2 == cVar1) {
          pcVar2 = pcVar2 + 1;
        }
        else {
          do {
            pcVar6 = pcVar6 + 1;
            if (pcVar6 == pcVar5 + lVar7) break;
          } while (*pcVar6 != cVar1);
          uStack_38 = 0xf;
          uStack_40 = 0;
          uStack_50 = 0;
          FUN_180577de0(&uStack_50,pcVar2,(longlong)pcVar6 - (longlong)pcVar2);
          FUN_180638fa0(*param_3,&uStack_50);
          pcVar2 = pcVar6;
          if (0xf < uStack_38) {
            func_0x000180745cac(CONCAT71(uStack_4f,uStack_50));
          }
        }
      }
      goto code_r0x00018070066f;
    }
    lVar7 = -1;
    do {
      lVar7 = lVar7 + 1;
    } while (param_2[lVar7] != '\0');
  }
  lVar7 = FUN_180701f20(param_1,param_2,0);
  while (lVar7 != -1) {
    if (*param_2 == '\0') {
      lVar3 = 0;
    }
    else {
      lVar3 = -1;
      do {
        lVar3 = lVar3 + 1;
      } while (param_2[lVar3] != '\0');
    }
    lVar3 = FUN_1805fb530(param_1,param_2,lVar7,lVar3);
    if (lVar3 == -1) {
      uVar4 = FUN_1805815f0(param_1,&uStack_50,lVar7,0xffffffffffffffff);
      FUN_180638fa0(*param_3,uVar4);
      if (0xf < uStack_38) {
        func_0x000180745cac(CONCAT71(uStack_4f,uStack_50));
      }
      break;
    }
    uVar4 = FUN_1805815f0(param_1,&uStack_50,lVar7);
    FUN_180638fa0(*param_3,uVar4);
    if (0xf < uStack_38) {
      func_0x000180745cac(CONCAT71(uStack_4f,uStack_50));
    }
    if (*param_2 != '\0') {
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (param_2[lVar7] != '\0');
    }
    lVar7 = FUN_180701f20(param_1,param_2,lVar3);
  }
code_r0x00018070066f:
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_78);
  return;
}

