
longlong FUN_1800380c0(undefined2 *param_1,undefined2 *param_2,longlong param_3)

{
  undefined2 *puVar1;
  undefined2 *puVar2;
  undefined2 *puVar3;
  
  if (param_1 != param_2) {
    puVar3 = (undefined2 *)(param_3 + 0x8a);
    puVar2 = param_1 + 0x45;
    do {
      puVar3[-0x41] = puVar2[-0x41];
      FUN_180030f00(puVar3 + -0x3d,puVar2 + -0x3d);
      *(undefined8 *)(puVar3 + -0x31) = *(undefined8 *)(puVar2 + -0x31);
      *(undefined8 *)(puVar3 + -0x2d) = *(undefined8 *)(puVar2 + -0x2d);
      FUN_180032250(puVar3 + -0x29,puVar2 + -0x29);
      puVar3[-0x1d] = puVar2[-0x1d];
      *(undefined1 *)(puVar3 + -0x1c) = *(undefined1 *)(puVar2 + -0x1c);
      *(undefined1 *)((longlong)puVar3 + -0x37) = *(undefined1 *)((longlong)puVar2 + -0x37);
      *(undefined1 *)(puVar3 + -1) = *(undefined1 *)(puVar2 + -1);
      *puVar3 = *puVar2;
      *(undefined4 *)(puVar3 + 1) = *(undefined4 *)(puVar2 + 1);
      FUN_180030f00(puVar3 + -0xd,puVar2 + -0xd);
      FUN_180032600(puVar3 + -0x19,puVar2 + -0x19);
      param_3 = param_3 + 0x90;
      puVar1 = puVar2 + 3;
      puVar3 = puVar3 + 0x48;
      puVar2 = puVar2 + 0x48;
    } while (puVar1 != param_2);
  }
  return param_3;
}

