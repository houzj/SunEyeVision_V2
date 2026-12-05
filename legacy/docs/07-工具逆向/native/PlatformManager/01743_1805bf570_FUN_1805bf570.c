
longlong FUN_1805bf570(undefined8 param_1,undefined4 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined4 *puVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  lVar2 = FUN_1805a3b70();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  puVar1 = (undefined4 *)(lVar2 + 0x20);
  if (puVar1 != (undefined4 *)0x0) {
    *puVar1 = *param_2;
    FUN_1805bfa10(lVar2 + 0x28,param_2 + 2,param_3,param_4,uVar3,puVar1,lVar2 + 0x28);
    FUN_1805bfa10(lVar2 + 0x38,param_2 + 6);
  }
  return lVar2;
}

