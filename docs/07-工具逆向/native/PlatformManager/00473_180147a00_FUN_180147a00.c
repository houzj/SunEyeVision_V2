
undefined4 FUN_180147a00(longlong param_1,undefined8 param_2,undefined4 param_3,undefined8 param_4)

{
  undefined4 *puVar1;
  int iVar2;
  undefined8 uVar3;
  undefined4 uStack_4;
  
  puVar1 = *(undefined4 **)(param_1 + 0x10);
  puVar1[0xb0] = 0;
  iVar2 = FUN_1801467e0(param_2);
  if (iVar2 == 0) {
    puVar1[0xac] = param_3;
    *(undefined8 *)(puVar1 + 0xb2) = param_4;
    func_0x0001807466a6(puVar1 + 0x9c,param_2);
    *puVar1 = 4;
    uVar3 = FUN_180148c2c();
    *(undefined8 *)(puVar1 + 0x92) = uVar3;
    uVar3 = func_0x000180746094(0x40);
    **(undefined8 **)(puVar1 + 0x92) = uVar3;
    FUN_180145d8c(**(undefined8 **)(puVar1 + 0x92));
    uVar3 = func_0x000180746094(0xa0);
    *(undefined8 *)(puVar1 + 0x98) = uVar3;
    func_0x00018014872c(*(undefined8 *)(puVar1 + 0x92),*(undefined8 *)(puVar1 + 0x98),FUN_180147c40)
    ;
    func_0x00018014a194(*(undefined8 *)(puVar1 + 0x92),puVar1 + 2,0);
    func_0x00018014f9a8(*(undefined8 *)(puVar1 + 0x92),puVar1 + 0x72);
    *(undefined4 **)(puVar1 + 0x74) = puVar1;
    FUN_18014fa30(puVar1 + 0x72,FUN_180147d90,(longlong)(int)puVar1[0xac],0);
    uStack_4 = FUN_1801485bc(puVar1 + 0x94,FUN_180147e20,*(undefined8 *)(param_1 + 0x10));
  }
  else {
    uStack_4 = 0x2000000;
  }
  return uStack_4;
}

