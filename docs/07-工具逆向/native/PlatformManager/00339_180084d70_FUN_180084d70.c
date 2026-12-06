
longlong FUN_180084d70(longlong param_1,undefined8 param_2)

{
  undefined2 uVar1;
  undefined4 uVar2;
  int iVar3;
  ulonglong *puVar4;
  ulonglong *puVar5;
  
  puVar5 = (ulonglong *)(param_1 + 0x10);
  param_1 = -0x10 - param_1;
  puVar4 = puVar5;
  do {
    iVar3 = func_0x00018074660a(puVar4 + -2,&UNK_180778678,5);
    if ((((iVar3 == 0) &&
         (iVar3 = func_0x000180084cf8(puVar4 + -2,*(undefined1 *)((longlong)puVar4 + -10)),
         iVar3 == 0)) && (*puVar4 < 0x100000000)) &&
       (iVar3 = FUN_180084d14(*puVar4,*(undefined4 *)((longlong)puVar4 + -4),param_2), iVar3 == 0))
    {
      return 0;
    }
    puVar4 = puVar4 + 2;
  } while ((longlong)puVar4 + param_1 < 0xffe1);
  do {
    iVar3 = func_0x00018074660a(puVar5 + -2,&UNK_180778670,4);
    if ((iVar3 == 0) && ((longlong)puVar5 + param_1 < 0xffe1)) {
      iVar3 = func_0x000180084cf8(puVar5 + -2,*(undefined1 *)((longlong)puVar5 + -0xb));
      if (((iVar3 == 0) && (iVar3 = func_0x00018074660a(puVar5,&UNK_180778668,5), iVar3 == 0)) &&
         (iVar3 = func_0x000180084cf8(puVar5,0xf), iVar3 == 0)) {
        uVar1 = *(undefined2 *)((longlong)puVar5 + 6);
        uVar2 = (undefined4)puVar5[1];
code_r0x000180084e92:
        iVar3 = FUN_180084d14(uVar2,uVar1,param_2);
        if (iVar3 == 0) {
          return 0;
        }
      }
    }
    else {
      iVar3 = func_0x00018074660a(puVar5 + -2,&UNK_180778668,5);
      if ((iVar3 == 0) && (iVar3 = func_0x000180084cf8(puVar5 + -2,0xf), iVar3 == 0)) {
        uVar1 = *(undefined2 *)((longlong)puVar5 + -10);
        uVar2 = (undefined4)puVar5[-1];
        goto code_r0x000180084e92;
      }
    }
    puVar5 = puVar5 + 2;
    if (0xfff0 < (longlong)puVar5 + param_1) {
      return (longlong)puVar5 + param_1;
    }
  } while( true );
}

