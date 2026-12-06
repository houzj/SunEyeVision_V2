
undefined4 FUN_18058b380(longlong param_1)

{
  int iVar1;
  undefined4 uVar2;
  
  if (param_1 == 0) {
    return 0;
  }
  uVar2 = 0;
  iVar1 = UnmapViewOfFile();
  if (iVar1 == 0) {
    uVar2 = GetLastError();
  }
  return uVar2;
}

