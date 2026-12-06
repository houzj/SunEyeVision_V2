// rea decompile_all
// name: FUN_180003f70
// address: 0x180003f70
// body: available
// range: 0x180003f70-0x1800040de inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_180003f70(undefined8 param_1,longlong param_2)

{
  int *piVar1;
  byte bVar2;
  ushort uVar3;
  ushort uVar4;
  char cVar5;
  undefined8 uVar6;
  undefined4 uVar7;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  uint local_70;
  uint local_68;
  undefined8 local_50;
  undefined8 *local_48;
  _RTL_CRITICAL_SECTION local_40;
  ulonglong local_18;
  
  local_50 = 0xfffffffffffffffe;
  local_18 = DAT_18005c000 ^ (ulonglong)auStack_98;
  local_48 = (undefined8 *)0x0;
  local_40.DebugInfo = (PRTL_CRITICAL_SECTION_DEBUG)0x0;
  local_40.LockCount = 0;
  local_40.RecursionCount = 0;
  local_40.OwningThread = (HANDLE)0x0;
  local_40.LockSemaphore = (HANDLE)0x0;
  local_40.SpinCount = 0;
  uVar6 = FUN_180005d60();
  FUN_180026fd0(uVar6,&local_48,*(undefined2 *)(param_2 + 0x12));
  if (local_48 == (undefined8 *)0x0) {
    cVar5 = FUN_180002bf0(4);
    if (cVar5 != '\0') {
      uVar3 = *(ushort *)(param_2 + 0x12);
      uVar4 = *(ushort *)(param_2 + 0x10);
      uVar6 = FUN_180002910();
      local_68 = (uint)uVar3;
      local_70 = (uint)uVar4;
      local_78 = 0x193;
      FUN_180002af0(uVar6,4,"[%s@%d] not find cmd [%d]--seqno[%d]",
                    "CMQCommBaseClient::ProcessRspCmd");
    }
    uVar7 = 0xffffffff;
  }
  else {
    *(uint *)(local_48 + 3) = (uint)*(byte *)(param_2 + 0x15);
    if ((HANDLE)local_48[2] != (HANDLE)0x0) {
      SetEvent((HANDLE)local_48[2]);
    }
    cVar5 = FUN_180002bf0(1);
    if (cVar5 != '\0') {
      bVar2 = *(byte *)(param_2 + 0x15);
      uVar3 = *(ushort *)(param_2 + 0x12);
      uVar6 = FUN_180002910();
      local_68 = (uint)bVar2;
      local_70 = (uint)uVar3;
      local_78 = 399;
      FUN_180002af0(uVar6,1,"[%s@%d] post signal seq[%d],errorcode[%d]",
                    "CMQCommBaseClient::ProcessRspCmd");
    }
    uVar7 = 0;
  }
  if (local_48 != (undefined8 *)0x0) {
    LOCK();
    piVar1 = (int *)(local_48 + 1);
    *piVar1 = *piVar1 + -1;
    UNLOCK();
    if ((*piVar1 == 0) && (*(char *)((longlong)local_48 + 0xc) == '\0')) {
      *(undefined1 *)((longlong)local_48 + 0xc) = 1;
      (**(code **)*local_48)(local_48,1);
    }
  }
  DeleteCriticalSection(&local_40);
  return uVar7;
}

