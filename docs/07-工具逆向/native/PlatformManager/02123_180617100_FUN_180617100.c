
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180617100(undefined8 param_1,undefined4 *param_2)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 auStack_68 [32];
  undefined4 uStack_48;
  undefined4 uStack_40;
  undefined4 uStack_38;
  char acStack_28 [16];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  uStack_48 = *param_2;
  acStack_28[0] = '\0';
  acStack_28[1] = '\0';
  acStack_28[2] = '\0';
  acStack_28[3] = '\0';
  acStack_28[4] = '\0';
  acStack_28[5] = '\0';
  acStack_28[6] = '\0';
  acStack_28[7] = '\0';
  acStack_28[8] = '\0';
  acStack_28[9] = '\0';
  acStack_28[10] = '\0';
  acStack_28[0xb] = '\0';
  acStack_28[0xc] = '\0';
  acStack_28[0xd] = '\0';
  acStack_28[0xe] = '\0';
  acStack_28[0xf] = '\0';
  uStack_40 = 0;
  _snprintf(acStack_28,0xf,&UNK_1807cea40,0x7d3);
  lVar1 = -1;
  do {
    lVar5 = lVar1;
    lVar1 = lVar5 + 1;
  } while (acStack_28[lVar5 + 1] != '\0');
  iVar3 = FUN_1806203a0(param_1,acStack_28,lVar5 + 2,1);
  if (iVar3 != 0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_38 = 0;
      uStack_40 = *param_2;
      uStack_48 = 0x841;
      FUN_18057a4b0(uVar4,4,&UNK_1807de5b8,&UNK_1807de4a8);
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_68);
  return;
}

