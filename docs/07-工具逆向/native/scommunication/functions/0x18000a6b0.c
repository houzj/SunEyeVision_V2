// rea decompile_all
// name: CHKR_FactoryCommunicationZeromq::HKR_CreateCommunicaton
// address: 0x18000a6b0
// body: available
// range: 0x18000a6b0-0x18000a8ef inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: virtual class CHKR_CommunicationBase * __ptr64 __cdecl
   CHKR_FactoryCommunicationZeromq::HKR_CreateCommunicaton(int,void * __ptr64) __ptr64 */

CHKR_CommunicationBase * __thiscall
CHKR_FactoryCommunicationZeromq::HKR_CreateCommunicaton
          (CHKR_FactoryCommunicationZeromq *this,int param_1,void *param_2)

{
  CHKR_CommunicationZeromqPair *this_00;
  CHKR_CommunicationZeromqRep *this_01;
  CHKR_CommunicationZeromqReq *this_02;
  CHKR_CommunicationZeromqPub *this_03;
  CHKR_CommunicationZeromqSub *this_04;
  CHKR_CommunicationZeromqDealer *this_05;
  CHKR_CommunicationZeromqRouter *this_06;
  CHKR_CommunicationZeromqPull *this_07;
  CHKR_CommunicationZeromqPush *this_08;
  CHKR_CommunicationZeromqXPub *this_09;
  CHKR_CommunicationZeromqXSub *this_10;
  CHKR_CommunicationZeromqStream *this_11;
  CHKR_CommunicationBase *pCVar1;
  
                    /* 0xa6b0  236
                       ?HKR_CreateCommunicaton@CHKR_FactoryCommunicationZeromq@@UEAAPEAVCHKR_CommunicationBase@@HPEAX@Z
                        */
  switch(param_1) {
  case 8:
    this_00 = (CHKR_CommunicationZeromqPair *)FUN_18000cd1c(0x20);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_00 != (CHKR_CommunicationZeromqPair *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationZeromqPair::CHKR_CommunicationZeromqPair(this_00,param_2);
    }
    break;
  case 9:
    this_01 = (CHKR_CommunicationZeromqRep *)FUN_18000cd1c(0x20);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_01 != (CHKR_CommunicationZeromqRep *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationZeromqRep::CHKR_CommunicationZeromqRep(this_01,param_2);
    }
    break;
  case 10:
    this_02 = (CHKR_CommunicationZeromqReq *)FUN_18000cd1c(0x20);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_02 != (CHKR_CommunicationZeromqReq *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationZeromqReq::CHKR_CommunicationZeromqReq(this_02,param_2);
    }
    break;
  case 0xb:
    this_03 = (CHKR_CommunicationZeromqPub *)FUN_18000cd1c(0x20);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_03 != (CHKR_CommunicationZeromqPub *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationZeromqPub::CHKR_CommunicationZeromqPub(this_03,param_2);
    }
    break;
  case 0xc:
    this_04 = (CHKR_CommunicationZeromqSub *)FUN_18000cd1c(0x20);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_04 != (CHKR_CommunicationZeromqSub *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationZeromqSub::CHKR_CommunicationZeromqSub(this_04,param_2);
    }
    break;
  case 0xd:
    this_05 = (CHKR_CommunicationZeromqDealer *)FUN_18000cd1c(0x20);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_05 != (CHKR_CommunicationZeromqDealer *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationZeromqDealer::CHKR_CommunicationZeromqDealer(this_05,param_2);
    }
    break;
  case 0xe:
    this_06 = (CHKR_CommunicationZeromqRouter *)FUN_18000cd1c(0x20);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_06 != (CHKR_CommunicationZeromqRouter *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationZeromqRouter::CHKR_CommunicationZeromqRouter(this_06,param_2);
    }
    break;
  case 0xf:
    this_07 = (CHKR_CommunicationZeromqPull *)FUN_18000cd1c(0x20);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_07 != (CHKR_CommunicationZeromqPull *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationZeromqPull::CHKR_CommunicationZeromqPull(this_07,param_2);
    }
    break;
  case 0x10:
    this_08 = (CHKR_CommunicationZeromqPush *)FUN_18000cd1c(0x20);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_08 != (CHKR_CommunicationZeromqPush *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationZeromqPush::CHKR_CommunicationZeromqPush(this_08,param_2);
    }
    break;
  case 0x11:
    this_09 = (CHKR_CommunicationZeromqXPub *)FUN_18000cd1c(0x20);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_09 != (CHKR_CommunicationZeromqXPub *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationZeromqXPub::CHKR_CommunicationZeromqXPub(this_09,param_2);
    }
    break;
  case 0x12:
    this_10 = (CHKR_CommunicationZeromqXSub *)FUN_18000cd1c(0x20);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_10 != (CHKR_CommunicationZeromqXSub *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationZeromqXSub::CHKR_CommunicationZeromqXSub(this_10,param_2);
    }
    break;
  case 0x13:
    this_11 = (CHKR_CommunicationZeromqStream *)FUN_18000cd1c(0x20);
    pCVar1 = (CHKR_CommunicationBase *)0x0;
    if (this_11 != (CHKR_CommunicationZeromqStream *)0x0) {
      pCVar1 = (CHKR_CommunicationBase *)
               CHKR_CommunicationZeromqStream::CHKR_CommunicationZeromqStream(this_11,param_2);
    }
    break;
  default:
    pCVar1 = (CHKR_CommunicationBase *)0x0;
  }
  return pCVar1;
}

