
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058f890(undefined8 param_1)

{
  char cVar1;
  int iVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  undefined1 auStack_78 [32];
  undefined4 uStack_58;
  undefined4 uStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 auStack_38 [3];
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_40 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_48 = 0;
  puVar4 = (undefined8 *)FUN_1806ab460(auStack_38,&UNK_1807cad50);
  if (7 < (ulonglong)puVar4[3]) {
    puVar4 = (undefined8 *)*puVar4;
  }
  iVar2 = _wcsicmp(puVar4,param_1);
  if (iVar2 != 0) {
    GetCurrentProcessId();
  }
  if (7 < uStack_20) {
    __3_YAXPEAX_Z(auStack_38[0]);
  }
  uVar5 = GetCurrentProcess();
  iVar2 = OpenProcessToken(uVar5,0xf01ff,&uStack_48);
  if (iVar2 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = GetLastError();
      uVar5 = FUN_18057a310();
      uStack_58 = 0x68c;
      uStack_50 = uVar3;
      FUN_18057a4b0(uVar5,4,&UNK_1807cad70,&UNK_1807cad58);
    }
    uStack_48 = 0;
  }
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar5 = FUN_18057a310();
    uStack_58 = 0x68f;
    FUN_18057a4b0(uVar5,2,&UNK_1807cadb0,&UNK_1807cad58);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_78);
  return;
}

