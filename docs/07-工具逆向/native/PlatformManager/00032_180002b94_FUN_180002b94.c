
undefined8 FUN_180002b94(longlong param_1)

{
  undefined8 uVar1;
  
  if (param_1 == 0) {
    uVar1 = 0xcb020001;
  }
  else {
    EnterCriticalSection();
    uVar1 = 0;
  }
  return uVar1;
}

