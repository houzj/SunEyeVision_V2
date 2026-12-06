
/* WARNING: Removing unreachable block (ram,0x0001804e4f08) */
/* WARNING: Removing unreachable block (ram,0x0001804e4f60) */
/* WARNING: Removing unreachable block (ram,0x0001804e4f8b) */
/* WARNING: Removing unreachable block (ram,0x0001804e4fa2) */

void FUN_1804e4ee0(void)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *unaff_RBP;
  undefined8 uStack_10;
  
  func_0x000180537c92();
  puVar2 = (undefined8 *)&stack0xfffffffffffffff8;
  cVar1 = '\x1a';
  do {
    unaff_RBP = unaff_RBP + -1;
    puVar2 = puVar2 + -1;
    *puVar2 = *unaff_RBP;
    cVar1 = cVar1 + -1;
  } while ('\0' < cVar1);
  do {
                    /* WARNING: Do nothing block with infinite loop */
  } while( true );
}

