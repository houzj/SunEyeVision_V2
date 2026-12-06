
void FUN_180745360(int param_1)

{
  code *pcVar1;
  undefined4 *puVar2;
  undefined4 uVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  ulonglong uVar6;
  
  puVar2 = puRam0000000180878b48;
  uVar6 = 0;
  uVar4 = uVar6;
  if (puRam0000000180878b48 != (undefined4 *)0x0) {
    uVar3 = GetLastError();
    uVar4 = TlsGetValue(*puVar2);
    SetLastError(uVar3);
  }
  *(undefined4 *)(uVar4 + 0x28) = 5;
  if (1 < param_1 - 1U) {
    exit(1);
    pcVar1 = (code *)swi(3);
    (*pcVar1)();
    return;
  }
  if ((*(byte *)(uVar4 + 0x194) & 1) != 0) {
    if (param_1 == 1) {
      uVar6 = (ulonglong)*(uint *)(uVar4 + 0x48);
    }
    else if (param_1 == 2) {
      uVar6 = 0xffffffff;
    }
    FUN_180743650();
    _endthreadex(uVar6);
  }
  while (puVar2 = puRam0000000180878b50, puRam0000000180878b50 != (undefined4 *)0x0) {
    uVar3 = GetLastError();
    puVar5 = (undefined8 *)TlsGetValue(*puVar2);
    SetLastError(uVar3);
    if (puVar5 == (undefined8 *)0x0) break;
    if ((code *)*puVar5 != (code *)0x0) {
      (*(code *)*puVar5)(puVar5[1]);
    }
    FUN_1807430f0(puRam0000000180878b50,puVar5[2]);
  }
  longjmp(uVar4 + 0x70,param_1);
  pcVar1 = (code *)swi(3);
  (*pcVar1)();
  return;
}

