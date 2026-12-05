
void FUN_1806f9c00(longlong *param_1)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  FUN_1806feff0();
  if (*param_1 != 0) {
    return;
  }
  puVar1 = (undefined8 *)param_1[2];
  if (*(char *)((longlong)param_1 + 0xc) == '\0') {
    if (puVar1 == (undefined8 *)0x0) {
      return;
    }
    if ((puVar1[4] == 0) || (FUN_1806ff240(puVar1), puVar1[5] != 0)) goto code_r0x000180745cac;
    uVar2 = puVar1[4];
  }
  else {
    if (puVar1 == (undefined8 *)0x0) {
      return;
    }
    if (puVar1[3] != 0) {
      if (puVar1[6] == 0) {
        free();
      }
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
    }
    FUN_1806ff190(puVar1);
    if (puVar1[2] != 0) goto code_r0x000180745cac;
    uVar2 = *puVar1;
  }
  free(uVar2);
code_r0x000180745cac:
                    /* WARNING: Could not recover jumptable at 0x000180745cac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(puVar1);
  return;
}

