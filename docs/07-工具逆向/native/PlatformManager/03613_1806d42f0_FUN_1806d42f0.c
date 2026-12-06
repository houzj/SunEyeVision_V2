
/* WARNING: Possible PIC construction at 0x0001806d431b: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x0001806d4320) */

void FUN_1806d42f0(void)

{
  undefined8 *puVar1;
  undefined1 auStackX_8 [32];
  
  puVar1 = puRam000000018085cdb8;
  if (puRam000000018085cdb8 != (undefined8 *)0x0) {
    FUN_1806e30f0(puRam000000018085cdb8,auStackX_8,*(undefined8 *)*puRam000000018085cdb8,
                  (undefined8 *)*puRam000000018085cdb8);
                    /* WARNING: Could not recover jumptable at 0x000180745cac. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    __3_YAXPEAX_Z(*puVar1);
    return;
  }
  return;
}

