
undefined8 * FUN_180744960(int param_1)

{
  undefined4 *puVar1;
  undefined4 uVar2;
  undefined8 *puVar3;
  
  puVar1 = puRam0000000180878b50;
  if (puRam0000000180878b50 == (undefined4 *)0x0) {
    return (undefined8 *)0x0;
  }
  uVar2 = GetLastError();
  puVar3 = (undefined8 *)TlsGetValue(*puVar1);
  SetLastError(uVar2);
  if (puVar3 != (undefined8 *)0x0) {
    if ((param_1 != 0) && ((code *)*puVar3 != (code *)0x0)) {
      (*(code *)*puVar3)(puVar3[1]);
    }
    FUN_1807430f0(puRam0000000180878b50,puVar3[2]);
  }
  return puVar3;
}

