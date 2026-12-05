
void FUN_180037db0(longlong param_1,longlong param_2)

{
  undefined8 *puVar1;
  
  if (param_2 != 0) {
    puVar1 = (undefined8 *)(param_1 + 0x28);
    do {
      if (puVar1 + -5 != (undefined8 *)0x0) {
        puVar1[-5] = 0;
        puVar1[-4] = 0;
        puVar1[-3] = 0;
        puVar1[-2] = 0;
        puVar1[-1] = 0;
        *puVar1 = 0;
        *(undefined1 *)(puVar1 + 1) = 0xff;
        *(undefined2 *)((longlong)puVar1 + 10) = 0;
        *(undefined4 *)((longlong)puVar1 + 0xc) = 0;
      }
      puVar1 = puVar1 + 7;
      param_2 = param_2 + -1;
    } while (param_2 != 0);
  }
  return;
}

