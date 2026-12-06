// rea decompile_all
// name: HKR_COMM_GlobalInit
// address: 0x180003050
// body: available
// range: 0x180003050-0x18000322b inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int HKR_COMM_GlobalInit(void)

{
  undefined8 *puVar1;
  int iVar2;
  undefined8 *puVar3;
  
                    /* 0x3050  343  HKR_COMM_GlobalInit */
  if (DAT_18001d85c != 0) {
    LOCK();
    DAT_18001d85c = DAT_18001d85c + 1;
    UNLOCK();
    return 0;
  }
  puVar1 = DAT_18001d650;
  if ((DAT_18001d650 == (undefined8 *)0x0) &&
     (puVar3 = (undefined8 *)FUN_18000cd1c(0x38), puVar1 = (undefined8 *)0x0,
     puVar3 != (undefined8 *)0x0)) {
    *(undefined1 *)(puVar3 + 1) = 0;
    *puVar3 = CHKR_HkrmqLoadLibrary::vftable;
    puVar3[5] = 0xf;
    puVar3[4] = 0;
    *(undefined1 *)(puVar3 + 2) = 0;
    FUN_180006840(puVar3 + 2,&PTR_180010590,0);
    *(undefined4 *)(puVar3 + 6) = 0;
    FUN_180009520(puVar3);
    puVar1 = puVar3;
  }
  DAT_18001d650 = puVar1;
  puVar1 = DAT_18001d648;
  if ((DAT_18001d648 == (undefined8 *)0x0) &&
     (puVar3 = (undefined8 *)FUN_18000cd1c(0x38), puVar1 = (undefined8 *)0x0,
     puVar3 != (undefined8 *)0x0)) {
    *(undefined1 *)(puVar3 + 1) = 0;
    *puVar3 = CPCIEMqLoadLibrary::vftable;
    puVar3[5] = 0xf;
    puVar3[4] = 0;
    *(undefined1 *)(puVar3 + 2) = 0;
    FUN_180006840(puVar3 + 2,&PTR_180010590,0);
    *(undefined4 *)(puVar3 + 6) = 0;
    FUN_180007b50(puVar3);
    puVar1 = puVar3;
  }
  DAT_18001d648 = puVar1;
  if (DAT_18001d650 == (undefined8 *)0x0) {
    if (DAT_18001d648 == (undefined8 *)0x0) {
      return -0x1ffffffe;
    }
LAB_180003190:
    iVar2 = *(int *)(DAT_18001d648 + 6);
    if (iVar2 != 0) goto LAB_1800031a3;
  }
  else if (DAT_18001d648 != (undefined8 *)0x0) goto LAB_180003190;
  if ((DAT_18001d650 == (undefined8 *)0x0) || (iVar2 = *(int *)(DAT_18001d650 + 6), iVar2 == 0)) {
    LOCK();
    UNLOCK();
    DAT_18001d85c = DAT_18001d85c + 1;
    return 0;
  }
LAB_1800031a3:
  if (iVar2 != 0) {
    if (DAT_18001d650 != (undefined8 *)0x0) {
      FUN_180009460();
      if (DAT_18001d650 != (undefined8 *)0x0) {
        (**(code **)*DAT_18001d650)(DAT_18001d650,1);
      }
      DAT_18001d650 = (undefined8 *)0x0;
    }
    if (DAT_18001d648 != (undefined8 *)0x0) {
      FUN_180007a70((longlong)DAT_18001d648);
      if (DAT_18001d648 != (undefined8 *)0x0) {
        (**(code **)*DAT_18001d648)(DAT_18001d648,1);
      }
      DAT_18001d648 = (undefined8 *)0x0;
    }
  }
  return iVar2;
}

