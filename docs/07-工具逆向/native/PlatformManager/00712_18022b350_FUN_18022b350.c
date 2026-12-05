
/* WARNING: Possible PIC construction at 0x00018022b378: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x00018022b37d) */
/* WARNING: Removing unreachable block (ram,0x00018022b476) */
/* WARNING: Removing unreachable block (ram,0x00018022b47a) */
/* WARNING: Removing unreachable block (ram,0x00018022b49e) */
/* WARNING: Removing unreachable block (ram,0x00018022b4a3) */
/* WARNING: Removing unreachable block (ram,0x00018022b45c) */
/* WARNING: Removing unreachable block (ram,0x00018022b487) */

void FUN_18022b350(longlong param_1)

{
  longlong lVar1;
  undefined8 *puVar2;
  
  lVar1 = func_0x0001802fa17f();
  do {
    *(longlong *)((longlong)register0x00000020 + -8) = lVar1;
    *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar1;
    puVar2 = (undefined8 *)((longlong)register0x00000020 + -0x10);
    register0x00000020 = (BADSPACEBASE *)((longlong)register0x00000020 + -0x10);
    *puVar2 = &UNK_18022b37d;
  } while( true );
}

