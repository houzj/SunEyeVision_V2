
/* WARNING: Removing unreachable block (ram,0x000180074f9f) */
/* WARNING: Removing unreachable block (ram,0x000180074fa4) */
/* WARNING: Removing unreachable block (ram,0x000180074fae) */
/* WARNING: Removing unreachable block (ram,0x000180074fb7) */

void FUN_180074f60(longlong param_1)

{
  *(void **)(param_1 + 0x38) = *(void **)(param_1 + 0x30);
  free(*(void **)(param_1 + 0x30));
  *(undefined8 *)(param_1 + 0x30) = 0;
  *(undefined8 *)(param_1 + 0x38) = 0;
  *(undefined8 *)(param_1 + 0x40) = 0;
  return;
}

