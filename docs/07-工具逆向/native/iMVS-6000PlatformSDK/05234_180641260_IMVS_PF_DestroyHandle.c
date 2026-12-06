
undefined8 IMVS_PF_DestroyHandle(longlong param_1)

{
  undefined8 *puVar1;
  longlong lVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined1 local_18 [16];
  
                    /* 0x641260  549  IMVS_PF_DestroyHandle */
  if (param_1 == 0) {
    return 0xe0000006;
  }
  plVar3 = (longlong *)FUN_180645280();
  if (plVar3 == (longlong *)0x0) {
    return 0xe0000006;
  }
  puVar1 = *(undefined8 **)*plVar3;
  while( true ) {
    if (puVar1 == (undefined8 *)*plVar3) {
      return 0xe0000006;
    }
    if (puVar1[2] == param_1) break;
    puVar1 = (undefined8 *)*puVar1;
  }
  lVar2 = puVar1[3];
  if (lVar2 == 0) {
    return 0xe0000006;
  }
  uVar4 = FUN_180661110();
  FUN_1806bd130(uVar4);
  FUN_180001070(local_18,lVar2);
  puVar1 = *(undefined8 **)*plVar3;
  do {
    if (puVar1 == (undefined8 *)*plVar3) {
LAB_18064130f:
      uVar4 = 0xe0000006;
LAB_180641314:
      FUN_1800010b0(local_18);
      return uVar4;
    }
    if (puVar1[3] == lVar2) {
      lVar2 = puVar1[2];
      if ((lVar2 != 0) && (lVar2 == param_1)) {
        FUN_180616b10(lVar2);
        FUN_180621760(lVar2);
        FUN_180622570();
        FUN_1806453a0(plVar3,lVar2);
        uVar4 = 0;
        goto LAB_180641314;
      }
      goto LAB_18064130f;
    }
    puVar1 = (undefined8 *)*puVar1;
  } while( true );
}

