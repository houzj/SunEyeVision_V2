
longlong FUN_18072d200(longlong param_1,longlong param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined4 uStack_18;
  undefined4 uStack_14;
  undefined8 uStack_10;
  
  uStack_10 = 0xfffffffffffffffe;
  puVar3 = (undefined8 *)0x0;
  uStack_18 = 0;
  cVar1 = FUN_180731940(param_1,*(undefined4 *)(param_2 + 0x38),param_2,&uStack_18);
  lVar4 = CONCAT44(uStack_14,uStack_18);
  if (cVar1 != '\0') {
    *(undefined1 *)(lVar4 + 8) = *(undefined1 *)(param_2 + 0x3c);
    *(undefined1 *)(CONCAT44(uStack_14,uStack_18) + 9) = 1;
    if (*(longlong *)(param_1 + 0x10) == 0) {
      puVar2 = (undefined8 *)func_0x000180745d1e(0x18);
      if (puVar2 != (undefined8 *)0x0) {
        *puVar2 = 0;
        puVar2[1] = 0;
        puVar2[2] = 0;
        puVar3 = puVar2;
      }
    }
    else {
      puVar3 = (undefined8 *)FUN_18072bc30(*(longlong *)(param_1 + 0x10),0);
    }
    *(undefined8 **)CONCAT44(uStack_14,uStack_18) = puVar3;
    lVar4 = CONCAT44(uStack_14,uStack_18);
  }
  return lVar4;
}

