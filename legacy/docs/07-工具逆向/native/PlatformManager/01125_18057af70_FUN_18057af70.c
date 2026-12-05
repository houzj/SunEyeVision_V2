
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057af70(undefined8 param_1,undefined8 param_2)

{
  char cVar1;
  int iVar2;
  undefined2 *puVar3;
  undefined1 auStack_248 [32];
  undefined2 uStack_228;
  undefined1 auStack_226 [526];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_248;
  iVar2 = CreateDirectoryW(param_2,0);
  if (((iVar2 == 0) && (iVar2 = GetLastError(), iVar2 != 0xb7)) && (iVar2 == 3)) {
    uStack_228 = 0;
    func_0x000180746610(auStack_226,0,0x206);
    wcscpy_s(&uStack_228,0x104,param_2);
    puVar3 = (undefined2 *)wcsrchr(&uStack_228,0x5c);
    if (puVar3 != (undefined2 *)0x0) {
      *puVar3 = 0;
      cVar1 = FUN_18057af70(param_1,&uStack_228);
      if ((cVar1 != '\0') && (iVar2 = CreateDirectoryW(param_2,0), iVar2 == 0)) {
        GetLastError();
      }
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_248);
  return;
}

